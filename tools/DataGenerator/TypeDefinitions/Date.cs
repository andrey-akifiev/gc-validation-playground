using System.Globalization;

namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class Date()
    : BaseTypeDefinition(
        nameof(Date),
        () => new DateTime(2020, 1, 1)
                .AddDays(_random.Next(0, 1000))
                .ToString("M/d/yyyy H:mm", CultureInfo.InvariantCulture))
{
}