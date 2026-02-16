namespace GcValidationPlayground.DataGenerator.Helpers;

public static class LocationHelper
{
    public static string GetTestDataValidationsRoot()
    {
        var dir = Path.GetFullPath(AppContext.BaseDirectory);
        for (int i = 0; i < 8; i++)
        {
            if (string.IsNullOrEmpty(dir)) break;
            if (File.Exists(Path.Combine(dir, "GcValidationPlayground.sln")))
                return dir;
            dir = Path.GetDirectoryName(dir) ?? "";
        }

        return Directory.GetCurrentDirectory();
    }
}