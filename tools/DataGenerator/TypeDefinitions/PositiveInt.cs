using System.Globalization;

namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class PositiveInt() 
    : BaseTypeDefinition(
        nameof(PositiveInt),
        () => _random.Next(1, int.MaxValue).ToString(CultureInfo.InvariantCulture))
{
}