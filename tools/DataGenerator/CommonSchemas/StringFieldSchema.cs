namespace GcValidationPlayground.DataGenerator.CommonSchemas;

/// <summary>
/// String field. MinLimit/MaxLimit represent min/max length (int).
/// </summary>
public class StringFieldSchema : FieldSchemaBase<string, int?>
{
    private static readonly Random Random = new();
    private readonly string _symbolsRange;

    public StringFieldSchema(
        string name,
        string symbolsRange,
        string displayName = nameof(String),
        int? minLimit = null,
        int? maxLimit = null)
            : base(name, displayName, typeof(string))
    {
        _symbolsRange = symbolsRange
                       ?? throw new ArgumentNullException(nameof(symbolsRange));
        MinLimit = minLimit;
        MaxLimit = maxLimit;
    }

    protected override string? GetAboveMaxLimitValue()
        => GetMaxLimit() is int.MaxValue
            ? GetRandomString(int.MaxValue)
            : GetRandomString(GetMaxLimit() + 1);

    protected override string? GetBelowMinLimitValue()
        => GetMinLimit() is int.MinValue or 1
            ? GetRandomString(1)
            : GetRandomString(GetMinLimit() - 1);

    protected int GetMaxLimit()
        => MaxLimit is null or int.MaxValue or < 1
            ? 1
            : MaxLimit.Value;

    protected override string? GetMaxLimitValue()
        => GetRandomString(GetMaxLimit());

    protected int GetMinLimit()
        => MinLimit is null or int.MinValue or < 1
            ? 1
            : MinLimit.Value;

    protected override string? GetMinLimitValue()
        => GetRandomString(GetMinLimit());

    protected override string GetRandomInvalidValue()
    {
        throw new NotImplementedException();
    }

    protected override string GetRandomValidValue()
        => GetRandomString(
            Random.Next(
                GetMinLimit(),
                GetMaxLimit()));

    protected override string GetWrongTypeValue() => "2025-01-15"; // date as wrong type for string that expects alphanumeric

    private string GetRandomString(int length)
    {
        if (length <= 0)
        {
            return string.Empty;
        }
        
        char[] s = new char[length];
        for (int i = 0; i < length; i++)
        {
            s[i] = _symbolsRange[Random.Next(_symbolsRange.Length)];
        }
        
        return new string(s);
    }
}