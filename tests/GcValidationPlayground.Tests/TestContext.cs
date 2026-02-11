using System.Reflection;
using System.Text.Json;

namespace GcValidationPlayground.Tests;

public static class TestContext
{
    public static string GetTestDataRoot()
    {
        var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
            ?? Environment.CurrentDirectory;
        while (dir != null)
        {
            var testData = Path.Combine(dir, "test-data");
            if (Directory.Exists(testData))
                return testData;
            dir = Path.GetDirectoryName(dir);
        }
        return Path.Combine(Environment.CurrentDirectory, "test-data");
    }

    public static string ApiBaseUrl { get; } =
        Environment.GetEnvironmentVariable("GCVALIDATION_API_URL") ?? "http://localhost:5220";

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
}
