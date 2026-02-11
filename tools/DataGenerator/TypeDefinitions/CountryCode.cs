namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class CountryCode()
    : BaseTypeDefinition(
        nameof(CountryCode),
        GetRandomCountryCode)
{
    private static string[] CountryCodes = ["US", "UK", "DE"];
    
    private static string GetRandomCountryCode()
        => CountryCodes[_random.Next(0, CountryCodes.Length)];
}