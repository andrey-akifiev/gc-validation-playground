namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class AlphaNumFieldSchema
    : StringFieldSchema
{
    public const string DisplayNameStandard = "Alphanumeric String";
    
    private const string SymbolsRange = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    
    public AlphaNumFieldSchema(
        string name = nameof(AlphaNumFieldSchema),
        int minLimit = 1,
        int maxLimit = int.MaxValue)
            : base(name, SymbolsRange, DisplayNameStandard, minLimit, maxLimit)
    {
        DisplayName = $"{DisplayNameStandard}: Length {GetMinLimit()} to {GetMaxLimit()}";
    }
}