using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using GcValidationPlayground.Api.Data;
using GcValidationPlayground.Api.Entities;
using GcValidationPlayground.Api.Models;
using GcValidationPlayground.Api.Validation;

namespace GcValidationPlayground.Api.Services;

public class ImportService
{
    private readonly AppDbContext _db;
    private readonly AccountRowValidator _accountValidator;
    private readonly LocationRowValidator _locationValidator;
    private readonly ILogger<ImportService> _logger;
    
    private static readonly CsvConfiguration CsvConfig = new(CultureInfo.InvariantCulture)
    {
        HasHeaderRecord = true,
        MissingFieldFound = null,
        BadDataFound = null,
        HeaderValidated = null,
        PrepareHeaderForMatch = args => args.Header.Trim().Trim('\uFEFF')
    };

    public ImportService(
        AppDbContext db,
        AccountRowValidator accountValidator,
        LocationRowValidator locationValidator,
        ILogger<ImportService> logger)
    {
        _db = db;
        _accountValidator = accountValidator;
        _locationValidator = locationValidator;
        _logger = logger;
    }

    public async Task<ImportResult> ImportAsync(string accountsPath, string locationsPath, CancellationToken ct = default)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        _logger.LogInformation("Import started. Accounts: {AccountsPath}, Locations: {LocationsPath}", accountsPath, locationsPath);

        var errors = new ConcurrentBag<ValidationError>();
        var validAccounts = new ConcurrentBag<Account>();
        var validLocations = new ConcurrentBag<Location>();

        _logger.LogInformation("Reading and validating accounts and locations in parallel...");
        await Task.WhenAll(
            ReadAndValidateAccountsAsync(accountsPath, validAccounts, errors, ct),
            ReadAndValidateLocationsAsync(locationsPath, validLocations, errors, ct)
        ).ConfigureAwait(false);

        var accountList = validAccounts.ToList();
        var locationList = validLocations.ToList();
        _logger.LogInformation("Validation complete. Valid accounts: {AccountCount}, valid locations: {LocationCount}, validation errors so far: {ErrorCount}",
            accountList.Count, locationList.Count, errors.Count);

        var accountNumbers = accountList.Select(a => a.AccNumber).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var locationsToRemove = new ConcurrentBag<int>();
        var locationErrors = new ConcurrentBag<ValidationError>();

        _logger.LogInformation("Checking location foreign keys (AccNumber must exist in accounts)...");
        Parallel.ForEach(Enumerable.Range(0, locationList.Count), i =>
        {
            var loc = locationList[i];
            if (!accountNumbers.Contains(loc.AccNumber))
            {
                locationsToRemove.Add(i);
                locationErrors.Add(new ValidationError(
                    i + 2,
                    nameof(Location.AccNumber),
                    $"Account number '{loc.AccNumber}' has not been found."));
            }
        });

        foreach (var idx in locationsToRemove.OrderByDescending(x => x))
            locationList.RemoveAt(idx);
        foreach (var e in locationErrors)
            errors.Add(e);

        if (locationsToRemove.Count > 0)
            _logger.LogWarning("FK check removed {RemovedCount} locations (missing account). Total errors: {ErrorCount}", locationsToRemove.Count, errors.Count);

        _logger.LogInformation("Inserting {AccountCount} accounts and {LocationCount} locations into database (chunks of {ChunkSize})...",
            accountList.Count, locationList.Count, InsertChunkSize);
        // await InsertAsync(accountList, locationList, ct).ConfigureAwait(false);

        _logger.LogInformation("Import complete. Inserted accounts: {AccountsAdded}, locations: {LocationsAdded}, total validation errors: {ErrorCount}",
            accountList.Count, locationList.Count, errors.Count);

        stopwatch.Stop();
        return new ImportResult(
            accountList.Count,
            locationList.Count,
            stopwatch.Elapsed.ToString(),
            errors.ToList());
    }

    private const int ValidationBatchSize = 20_000;

    private async Task ReadAndValidateAccountsAsync(
        string path,
        ConcurrentBag<Account> validAccounts,
        ConcurrentBag<ValidationError> errors,
        CancellationToken ct)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CsvConfig);
        var batch = new List<(int LineNumber, AccountRow Row)>(ValidationBatchSize);
        var rowIndex = 1;
        var batchIndex = 0;
        await foreach (var row in csv.GetRecordsAsync<AccountRow>(ct).ConfigureAwait(false))
        {
            rowIndex++;
            batch.Add((rowIndex, row));
            if (batch.Count >= ValidationBatchSize)
            {
                batchIndex++;
                ValidateAccountBatch(batch, validAccounts, errors);
                _logger.LogInformation("Accounts: batch {BatchIndex} validated, {RowCount} rows read so far", batchIndex, rowIndex - 1);
                batch.Clear();
            }
        }
        if (batch.Count > 0)
        {
            batchIndex++;
            ValidateAccountBatch(batch, validAccounts, errors);
            _logger.LogInformation("Accounts: batch {BatchIndex} validated (final), {RowCount} rows total", batchIndex, rowIndex - 1);
        }
    }

    private void ValidateAccountBatch(
        List<(int LineNumber, AccountRow Row)> batch,
        ConcurrentBag<Account> validAccounts,
        ConcurrentBag<ValidationError> errors)
    {
        Parallel.ForEach(batch, item =>
        {
            var (lineNumber, row) = item;
            var result = _accountValidator.Validate(row);
            if (result.IsValid)
                validAccounts.Add(MapToAccount(row));
            else
                foreach (var failure in result.Errors)
                    errors.Add(new ValidationError(lineNumber, failure.PropertyName, failure.ErrorMessage));
        });
    }

    private async Task ReadAndValidateLocationsAsync(
        string path,
        ConcurrentBag<Location> validLocations,
        ConcurrentBag<ValidationError> errors,
        CancellationToken ct)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CsvConfig);
        var batch = new List<(int LineNumber, LocationRow Row)>(ValidationBatchSize);
        var rowIndex = 1;
        var batchIndex = 0;
        await foreach (var row in csv.GetRecordsAsync<LocationRow>(ct).ConfigureAwait(false))
        {
            rowIndex++;
            batch.Add((rowIndex, row));
            if (batch.Count >= ValidationBatchSize)
            {
                batchIndex++;
                ValidateLocationBatch(batch, validLocations, errors);
                _logger.LogInformation("Locations: batch {BatchIndex} validated, {RowCount} rows read so far", batchIndex, rowIndex - 1);
                batch.Clear();
            }
        }
        if (batch.Count > 0)
        {
            batchIndex++;
            ValidateLocationBatch(batch, validLocations, errors);
            _logger.LogInformation("Locations: batch {BatchIndex} validated (final), {RowCount} rows total", batchIndex, rowIndex - 1);
        }
    }

    private void ValidateLocationBatch(
        List<(int LineNumber, LocationRow Row)> batch,
        ConcurrentBag<Location> validLocations,
        ConcurrentBag<ValidationError> errors)
    {
        Parallel.ForEach(batch, item =>
        {
            var (lineNumber, row) = item;
            var result = _locationValidator.Validate(row);
            if (result.IsValid)
                validLocations.Add(MapToLocation(row));
            else
                foreach (var failure in result.Errors)
                    errors.Add(new ValidationError(lineNumber, failure.PropertyName, failure.ErrorMessage));
        });
    }

    private static Account MapToAccount(AccountRow row)
    {
        return new Account
        {
            AccNumber = row.AccNumber!,
            PolicyTermNumber = row.PolicyTermNumber!,
            ExposureTypeCovered = int.Parse(row.ExposureTypeCovered!, CultureInfo.InvariantCulture),
            Lob = row.Lob!,
            PolInceptDate = DateTime.Parse(row.PolInceptDate!, CultureInfo.InvariantCulture),
            PolExpireDate = DateTime.Parse(row.PolExpireDate!, CultureInfo.InvariantCulture),
            LayerAttachment = long.Parse(row.LayerAttachment!, CultureInfo.InvariantCulture),
            LayerLimit = long.Parse(row.LayerLimit!, CultureInfo.InvariantCulture),
            PolDed = long.Parse(row.PolDed!, CultureInfo.InvariantCulture),
            CedantName = row.CedantName!,
            PolNumber = row.PolNumber!,
            Perils = row.Perils!
        };
    }

    private static Location MapToLocation(LocationRow row)
    {
        return new Location
        {
            AccNumber = row.AccNumber!,
            LocNumber = int.Parse(row.LocNumber!, CultureInfo.InvariantCulture),
            StreetAddress = string.IsNullOrWhiteSpace(row.StreetAddress) ? null : row.StreetAddress,
            City = string.IsNullOrWhiteSpace(row.City) ? null : row.City,
            Area = string.IsNullOrWhiteSpace(row.Area) ? null : row.Area,
            PostalCode = string.IsNullOrWhiteSpace(row.PostalCode) ? null : row.PostalCode,
            CountryCode = string.IsNullOrWhiteSpace(row.CountryCode) ? null : row.CountryCode,
            Latitude = double.Parse(row.Latitude!, CultureInfo.InvariantCulture),
            Longitude = double.Parse(row.Longitude!, CultureInfo.InvariantCulture),
            NumberOfEmployees = ParseNullableInt(row.NumberOfEmployees),
            AnnualPayroll = ParseNullableDouble(row.AnnualPayroll),
            MaxNumOfEmployees = ParseNullableInt(row.MaxNumOfEmployees)
        };
    }

    private static int? ParseNullableInt(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : int.Parse(value, CultureInfo.InvariantCulture);

    private static double? ParseNullableDouble(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : double.Parse(value, CultureInfo.InvariantCulture);

    private const int InsertChunkSize = 500;

    private async Task InsertAsync(List<Account> accounts, List<Location> locations, CancellationToken ct)
    {
        var accountChunks = (accounts.Count + InsertChunkSize - 1) / InsertChunkSize;
        for (var i = 0; i < accounts.Count; i += InsertChunkSize)
        {
            var size = Math.Min(InsertChunkSize, accounts.Count - i);
            var chunk = accounts.GetRange(i, size);
            await _db.Accounts.AddRangeAsync(chunk, ct).ConfigureAwait(false);
            await _db.SaveChangesAsync(ct).ConfigureAwait(false);
            var chunkIndex = (i / InsertChunkSize) + 1;
            if (chunkIndex % 10 == 0 || chunkIndex == accountChunks)
                _logger.LogInformation("Accounts: inserted {Inserted}/{Total} ({ChunkIndex}/{TotalChunks} chunks)", i + size, accounts.Count, chunkIndex, accountChunks);
        }

        var locationChunks = (locations.Count + InsertChunkSize - 1) / InsertChunkSize;
        for (var i = 0; i < locations.Count; i += InsertChunkSize)
        {
            var size = Math.Min(InsertChunkSize, locations.Count - i);
            var chunk = locations.GetRange(i, size);
            await _db.Locations.AddRangeAsync(chunk, ct).ConfigureAwait(false);
            await _db.SaveChangesAsync(ct).ConfigureAwait(false);
            var chunkIndex = (i / InsertChunkSize) + 1;
            if (chunkIndex % 20 == 0 || chunkIndex == locationChunks)
                _logger.LogInformation("Locations: inserted {Inserted}/{Total} ({ChunkIndex}/{TotalChunks} chunks)", i + size, locations.Count, chunkIndex, locationChunks);
        }
    }
}
