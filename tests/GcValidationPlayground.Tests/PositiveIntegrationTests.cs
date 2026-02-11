using System.Net.Http.Json;
using System.Text.Json;
using GcValidationPlayground.Api.Models;

namespace GcValidationPlayground.Tests;

/// <summary>
/// Integration tests for valid datasets (baseline when everything is fine).
/// </summary>
[TestFixture]
public class PositiveIntegrationTests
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
    [TestCase("1-1", 1, 1)]
    [TestCase("100-1000", 100, 1000)]
    [TestCase("1000-10000", 1000, 10000)]
    [TestCase("10000-100000", 10000, 100000)]
    public async Task Import_ValidDataset_ReturnsExpectedCounts(string folder, int expectedAccounts, int expectedLocations)
    {
        var accountsPath = Path.Combine(_testDataRoot, folder, "accounts.csv");
        var locationsPath = Path.Combine(_testDataRoot, folder, "locations.csv");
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
        Assert.That(result!.AccountsAdded, Is.EqualTo(expectedAccounts), "AccountsAdded");
        Assert.That(result.LocationsAdded, Is.EqualTo(expectedLocations), "LocationsAdded");
        Assert.That(result.Errors, Is.Empty, "Errors should be empty for valid data");
    }
}
