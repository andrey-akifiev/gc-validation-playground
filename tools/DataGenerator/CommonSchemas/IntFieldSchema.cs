namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class IntFieldSchema : FieldSchemaBase<int, int?>
{
    private static readonly Random Random = new();

    public IntFieldSchema(
        string name = nameof(IntFieldSchema),
        string displayName = "Integer Number",
        int minLimit = int.MinValue,
        int maxLimit = int.MaxValue)
            : base(name, displayName, typeof(int))
    {
        MinLimit = minLimit;
        MaxLimit = maxLimit;
    }

    protected override int GetAboveMaxLimitValue()
        => MaxLimit is null or int.MaxValue
            ? int.MaxValue
            : MaxLimit.Value + 1;

    protected override int GetBelowMinLimitValue()
        => MinLimit is null or int.MinValue
            ? int.MinValue
            : MinLimit.Value - 1;

    protected override int GetMinLimitValue()
        => MinLimit is null or int.MinValue
            ? int.MinValue
            : MinLimit.Value;

    protected override int GetMaxLimitValue()
        => MaxLimit is null or int.MaxValue
            ? int.MaxValue
            : MaxLimit.Value;

    protected override int GetRandomInvalidValue()
    {
        throw new NotImplementedException();
    }

    protected override int GetRandomValidValue()
        => Random.Next(GetMinLimitValue(), GetMaxLimitValue());

    protected override string GetWrongTypeValue() => "not-a-number";
}