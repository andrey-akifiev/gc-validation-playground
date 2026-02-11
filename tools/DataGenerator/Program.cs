using System.Globalization;
using System.Text;

using GcValidationPlayground.DataGenerator;
using GcValidationPlayground.DataGenerator.TypeDefinitions;

return await new ProgramMain().Run(
    Environment.GetCommandLineArgs().Skip(1).ToList());

// ----- Program entry -----

internal class ProgramMain
{
    private const string AccountsFileKeyColumnName = "AccNumber";

    private static readonly ColumnDefinition[] AccountsFileDefinition =
    [
        new(AccountsFileKeyColumnName, nameof(AlphaNum15)),
        new("POLICYTERMNUMBER", nameof(AlphaNum15)),
        new("EXPOSURETYPECOVERED", nameof(PositiveInt)),
        new("LOB", nameof(AlphaNum15)),
        new("PolInceptDate", nameof(Date)),
        new("PolExpireDate", nameof(Date)),
        new("LayerAttachment", nameof(PositiveLong)),
        new("LayerLimit", nameof(PositiveLong)),
        new("PolDed", nameof(PositiveLong)),
        new("CedantName", nameof(AlphaNum15)),
        new("PolNumber", nameof(AlphaNum15)),
        new("Perils", nameof(AlphaNum15)),
    ];

    private static readonly ColumnDefinition[] LocationsFileDefinition =
    [
        new(AccountsFileKeyColumnName, nameof(AlphaNum15)),
        new("LocNumber", nameof(PositiveInt)),
        new("StreetAddress", nameof(AlphaNum200)),
        new("City", nameof(AlphaNum15)),
        new("Area", nameof(AlphaNum15)),
        new("PostalCode", nameof(PostalCode)),
        new("CountryCode", nameof(CountryCode)),
        new("Latitude", nameof(Latitude)),
        new("Longitude", nameof(Longitude)),
        new("NumberOfEmployees", nameof(PositiveInt)),
        new("AnnualPayroll", nameof(PositiveDouble)),
        new("MaxNumOfEmployees", nameof(PositiveInt)),
    ];

    private static readonly Dictionary<string, BaseTypeDefinition> TypeDefinitions =
        new BaseTypeDefinition[]
        {
            new AlphaNum15(),
            new AlphaNum200(),
            new CountryCode(),
            new Date(),
            new Latitude(),
            new Longitude(),
            new PositiveDouble(),
            new PositiveInt(),
            new PositiveLong(),
            new PostalCode(),
        }.ToDictionary(k => k.Name, v => v);

    private readonly List<string?> _accountNumbers = new ();

    public async Task<int> Run(List<string> cmdArgs)
    {
        if (cmdArgs.Count < 2)
        {
            PrintUsage();
            return 1;
        }

        string scenarioType = cmdArgs[0];
        int accountCount = int.Parse(cmdArgs[1], CultureInfo.InvariantCulture);
        int locationsPerAccount =
            cmdArgs.Count >= 3
                ? int.Parse(cmdArgs[2], CultureInfo.InvariantCulture)
                : 10;

        if (scenarioType.ToLowerInvariant() != "valid")
        {
            Console.WriteLine($"Error: Only scenario type 'valid' is supported. Got: {scenarioType}");
            return 1;
        }

        int locationCount = accountCount * locationsPerAccount;
        string outputDir = GetOutputPath(scenarioType, accountCount, locationCount);

        Directory.CreateDirectory(outputDir);

        await GenerateAccountsFile(Path.Combine(outputDir, "accounts.csv"), accountCount);
        await GenerateLocationsFile(Path.Combine(outputDir, "locations.csv"), locationsPerAccount);

        Console.WriteLine($"Generated valid {accountCount} accounts, {locationCount} locations -> {outputDir}");
        return 0;
    }

    private async Task GenerateAccountsFile(string path, int length)
    {
        await using StreamWriter writer = new(path, false, new UTF8Encoding(false));

        string header = string.Join(",", AccountsFileDefinition.Select(c => c.ColumnName));
        await writer
            .WriteLineAsync(header)
            .ConfigureAwait(false);

        for (int idx = 0; idx < length; idx++)
        {
            (string? accountNumber, string rowValue) = GenerateAccountsFileRow();
            _accountNumbers.Add(accountNumber);
            await writer
                .WriteLineAsync(rowValue)
                .ConfigureAwait(false);
        }
    }

    public async Task GenerateLocationsFile(string path, int ratio)
    {
        await using StreamWriter writer = new(path, false, new UTF8Encoding(false));

        string header = string.Join(",", LocationsFileDefinition.Select(c => c.ColumnName));
        await writer
            .WriteLineAsync(header)
            .ConfigureAwait(false);

        string[] values = new string[AccountsFileDefinition.Length];

        foreach (var accountNumber in _accountNumbers)
        {
            for (int idx = 0; idx < ratio; idx++)
            {
                for (int colIdx = 0; colIdx < LocationsFileDefinition.Length; colIdx++)
                {
                    if (LocationsFileDefinition[colIdx].ColumnName == AccountsFileKeyColumnName)
                    {
                        values[colIdx] = accountNumber ?? string.Empty;
                    }
                    else
                    {
                        values[colIdx] =
                            TypeDefinitions[LocationsFileDefinition[colIdx].DataType].ValidValueFactory();
                    }
                }

                await writer
                    .WriteLineAsync(string.Join(',', values))
                    .ConfigureAwait(false);
            }
        }
    }

    private static (string? AccountNumber, string RowValue) GenerateAccountsFileRow()
    {
        string? accountNumber = null;
        string[] values = new string[AccountsFileDefinition.Length];
        for (int idx = 0; idx < AccountsFileDefinition.Length; idx++)
        {
            string value = TypeDefinitions[AccountsFileDefinition[idx].DataType].ValidValueFactory();
            values[idx] = value;

            if (AccountsFileDefinition[idx].ColumnName == AccountsFileKeyColumnName)
            {
                accountNumber = value;
            }
        }

        return (accountNumber, string.Join(',', values));
    }

    static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  <scenarioType> <accountCount> [locationsPerAccount]");
        Console.WriteLine("  scenarioType: only 'valid' is supported.");
        Console.WriteLine("  accountCount: number of account records.");
        Console.WriteLine("  locationsPerAccount: number of locations per account (default: 10).");
        Console.WriteLine("");
        Console.WriteLine("Output is written under test-data/<scenario>/<accountCount>-<locationCount>/");
        Console.WriteLine("Example: valid 100 10 -> test-data/valid/100-1000/");
    }

    static string GetOutputPath(string scenarioType, int accountCount, int locationCount)
    {
        string scenarioFolder = scenarioType.ToLowerInvariant() switch
        {
            "valid" => "valid",
            _ => throw new ArgumentException($"Unknown scenario type: {scenarioType}. Only 'valid' is supported.")
        };
        string scenarioName = $"{accountCount}-{locationCount}";
        return Path.Combine("..", "..", "test-data", scenarioFolder, scenarioName);
    }
}