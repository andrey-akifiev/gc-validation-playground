using Microsoft.AspNetCore.Mvc;
using GcValidationPlayground.Api.Models;
using GcValidationPlayground.Api.Services;

namespace GcValidationPlayground.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    private readonly ImportService _importService;

    public ImportController(ImportService importService)
    {
        _importService = importService;
    }

    /// <summary>Import using server-accessible file paths (e.g. for integration tests or shared storage).</summary>
    [HttpPost]
    public async Task<ActionResult<ImportResult>> Import([FromBody] ImportRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.AccountsPath) || string.IsNullOrWhiteSpace(request.LocationsPath))
            return BadRequest("AccountsPath and LocationsPath are required.");

        if (!System.IO.File.Exists(request.AccountsPath))
            return BadRequest($"Accounts file not found: {request.AccountsPath}");
        if (!System.IO.File.Exists(request.LocationsPath))
            return BadRequest($"Locations file not found: {request.LocationsPath}");

        var result = await _importService.ImportAsync(
            request.AccountsPath,
            request.LocationsPath,
            cancellationToken).ConfigureAwait(false);

        return Ok(result);
    }

    /// <summary>Import using uploaded files (for browser UI).</summary>
    [HttpPost("upload")]
    [RequestSizeLimit(500_000_000)] // 500 MB
    public async Task<ActionResult<ImportResult>> ImportUpload(
        IFormFile? accountsFile,
        IFormFile? locationsFile,
        CancellationToken cancellationToken)
    {
        if (accountsFile == null || accountsFile.Length == 0)
            return BadRequest("Accounts file is required.");
        if (locationsFile == null || locationsFile.Length == 0)
            return BadRequest("Locations file is required.");

        var tempDir = Path.Combine(Path.GetTempPath(), "GcValidation", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var accountsPath = Path.Combine(tempDir, "accounts.csv");
        var locationsPath = Path.Combine(tempDir, "locations.csv");
        try
        {
            await using (var af = System.IO.File.Create(accountsPath))
                await accountsFile.CopyToAsync(af, cancellationToken).ConfigureAwait(false);
            await using (var lf = System.IO.File.Create(locationsPath))
                await locationsFile.CopyToAsync(lf, cancellationToken).ConfigureAwait(false);

            var result = await _importService.ImportAsync(accountsPath, locationsPath, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }
        finally
        {
            try
            {
                if (System.IO.File.Exists(accountsPath)) System.IO.File.Delete(accountsPath);
                if (System.IO.File.Exists(locationsPath)) System.IO.File.Delete(locationsPath);
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir);
            }
            catch { /* best effort cleanup */ }
        }
    }
}
