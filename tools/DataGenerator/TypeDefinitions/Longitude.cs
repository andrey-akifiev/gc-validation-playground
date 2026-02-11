using System.Globalization;

namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class Longitude()
    : BaseTypeDefinition(
        nameof(Longitude),
        GetRandomLongitude)
{
    private static string GetRandomLongitude()
        => (_random.NextDouble() * 360.0 - 180.0).ToString(CultureInfo.InvariantCulture);
}