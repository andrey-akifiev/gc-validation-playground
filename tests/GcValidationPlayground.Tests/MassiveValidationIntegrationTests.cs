using System.Net.Http.Json;
using GcValidationPlayground.Api.Models;

namespace GcValidationPlayground.Tests;

/// <summary>
/// Integration tests for datasets with many records and random validation errors.
/// </summary>
[TestFixture]
public class MassiveValidationIntegrationTests
{
    private HttpClient _client = null!;
    private string _testDataRoot = null!;

    [SetUp]
    public void SetUp()
    {
        _client = new HttpClient { BaseAddress = new Uri(TestContext.ApiBaseUrl) };
        _testDataRoot = TestContext.GetTestDataRoot();
    }

    [TearDown]
    public void TearDown() => _client?.Dispose();

    [Test]
    [TestCase("invalid-massive/100-1000-5pct")]
    public async Task Import_InvalidMassive_ReturnsResultWithErrors(string folder)
    {
        var dir = Path.Combine(_testDataRoot, folder);
        var accountsPath = Path.Combine(dir, "accounts.csv");
        var locationsPath = Path.Combine(dir, "locations.csv");
        if (!File.Exists(accountsPath) || !File.Exists(locationsPath))
        {
            Assert.Ignore($"Test data not found: {folder}");
            return;
        }

        var request = new ImportRequest(accountsPath, locationsPath);
        var response = await _client.PostAsJsonAsync("/api/import", request);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ImportResult>(TestContext.JsonOptions);
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Errors, Is.Not.Empty, "Massive invalid dataset should produce errors");
    }
}
