using System.Globalization;

namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class Latitude()
    : BaseTypeDefinition(
        nameof(Latitude),
        GetRandomLatitude)
{
    private static string GetRandomLatitude()
        => (_random.NextDouble() * 180.0 - 90.0).ToString(CultureInfo.InvariantCulture);
}