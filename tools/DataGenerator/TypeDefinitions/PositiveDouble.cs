using System.Globalization;

namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class PositiveDouble()
    : BaseTypeDefinition(
        nameof(PositiveDouble),
        () => (_random.Next(1, int.MaxValue) * 1.0d).ToString(CultureInfo.InvariantCulture))
{
}