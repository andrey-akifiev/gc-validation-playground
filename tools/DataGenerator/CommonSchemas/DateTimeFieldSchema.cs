namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class DateTimeFieldSchema : FieldSchemaBase<DateTime, DateTime?>
{
    private static readonly Random Random = new();

    public DateTimeFieldSchema(string name = nameof(DateTimeFieldSchema))
        : base(name, nameof(DateTime), typeof(DateTime))
    {
    }

    public string Format { get; init; } = "yyyy-MM-dd";

    protected override DateTime GetAboveMaxLimitValue()
        => MaxLimit is null || MaxLimit == DateTime.MaxValue
            ? DateTime.MaxValue
            : MaxLimit.Value.AddDays(1);

    protected override DateTime GetBelowMinLimitValue()
        => MinLimit is null || MinLimit == DateTime.MinValue
            ? DateTime.MinValue
            : MinLimit.Value.AddDays(-1);

    protected override DateTime GetMinLimitValue()
        => MinLimit is null || MinLimit == DateTime.MinValue
            ? DateTime.MinValue
            : MinLimit.Value;

    protected override DateTime GetMaxLimitValue()
        => MaxLimit is null || MaxLimit == DateTime.MaxValue
            ? DateTime.MaxValue
            : MaxLimit.Value;

    protected override DateTime GetRandomInvalidValue()
    {
        throw new NotImplementedException();
    }

    protected override DateTime GetRandomValidValue()
        => new DateTime(
            Random.NextInt64(
                GetMinLimitValue().Ticks,
                GetMaxLimitValue().Ticks));

    protected override string GetWrongTypeValue() => "not-a-date";
}