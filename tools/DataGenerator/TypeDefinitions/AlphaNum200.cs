namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class AlphaNum200()
    : BaseTypeDefinition(
        nameof(AlphaNum200),
        () => GetRandomAlphaNumeric(200))
{
}