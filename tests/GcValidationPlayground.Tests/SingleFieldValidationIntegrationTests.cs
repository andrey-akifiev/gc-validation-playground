using System.Net.Http.Json;
using GcValidationPlayground.Api.Models;

namespace GcValidationPlayground.Tests;

/// <summary>
/// Integration tests for single-field validation: one property, one violation per dataset.
/// </summary>
[TestFixture]
public class SingleFieldValidationIntegrationTests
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
    [TestCase("invalid/accounts_AccNumber_empty")]
    [TestCase("invalid/accounts_AccNumber_whitespace")]
    [TestCase("invalid/accounts_AccNumber_tooshort")]
    [TestCase("invalid/accounts_ExposureTypeCovered_notint")]
    [TestCase("invalid/accounts_ExposureTypeCovered_zero")]
    [TestCase("invalid/accounts_PolInceptDate_invaliddate")]
    [TestCase("invalid/locations_AccNumber_empty")]
    [TestCase("invalid/locations_LocNumber_zero")]
    [TestCase("invalid/locations_LocNumber_negative")]
    [TestCase("invalid/locations_Latitude_latoverflow")]
    [TestCase("invalid/locations_Longitude_lonoverflow")]
    public async Task Import_InvalidSingleField_ReturnsErrors(string folder)
    {
        var invalidRoot = Path.Combine(_testDataRoot, folder);
        var accountsPath = Path.Combine(invalidRoot, "accounts.csv");
        var locationsPath = Path.Combine(invalidRoot, "locations.csv");
        if (!Directory.Exists(invalidRoot) || !File.Exists(accountsPath) || !File.Exists(locationsPath))
        {
            Assert.Ignore($"Test data not found: {folder}");
            return;
        }

        var request = new ImportRequest(accountsPath, locationsPath);
        var response = await _client.PostAsJsonAsync("/api/import", request);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ImportResult>(TestContext.JsonOptions);
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Errors, Is.Not.Empty, $"Dataset {folder} should produce at least one validation error");
    }
}
