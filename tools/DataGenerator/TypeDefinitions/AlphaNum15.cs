namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class AlphaNum15() : BaseTypeDefinition(
    nameof(AlphaNum15),
    () => GetRandomAlphaNumeric(15))
{
}