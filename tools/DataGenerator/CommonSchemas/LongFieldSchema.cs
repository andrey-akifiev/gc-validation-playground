namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class LongFieldSchema : FieldSchemaBase<long, long?>
{
    private static readonly Random Random = new();

    public LongFieldSchema(
        string name = nameof(LongFieldSchema),
        string displayName = "Long Integer Number",
        long minLimit = long.MinValue,
        long maxLimit = long.MaxValue)
            : base(name, displayName, typeof(long))
    {
        MinLimit = minLimit;
        MaxLimit = maxLimit;
    }

    protected override long GetAboveMaxLimitValue()
        => MaxLimit is null or long.MaxValue
            ? long.MaxValue
            : MaxLimit.Value + 1;

    protected override long GetBelowMinLimitValue()
        => MinLimit is null or long.MinValue
            ? long.MinValue
            : MinLimit.Value - 1;

    protected override long GetMinLimitValue()
        => MinLimit is null or long.MinValue
            ? long.MinValue
            : MinLimit.Value;

    protected override long GetMaxLimitValue()
        => MaxLimit is null or long.MaxValue
            ? long.MaxValue
            : MaxLimit.Value;

    protected override long GetRandomInvalidValue()
    {
        throw new NotImplementedException();
    }

    protected override long GetRandomValidValue()
        => Random.NextInt64(GetMinLimitValue(), GetMaxLimitValue());

    protected override long GetValidValue()
        => GetRandomValidValue();

    protected override string GetWrongTypeValue() => "not-a-number";
}