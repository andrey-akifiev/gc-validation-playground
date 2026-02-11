using System.Globalization;

namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class PositiveLong() 
    : BaseTypeDefinition(
        nameof(PositiveLong),
        () => _random.NextInt64(1, long.MaxValue).ToString(CultureInfo.InvariantCulture))
{
}