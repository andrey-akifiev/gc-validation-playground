namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class PostalCode()
    : BaseTypeDefinition(
        nameof(PostalCode),
        GetRandomPostalCode)
{
    private static string GetRandomPostalCode()
    {
        return "10101";
    }
}