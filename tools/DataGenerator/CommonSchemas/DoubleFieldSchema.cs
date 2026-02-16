using System.Globalization;

namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class DoubleFieldSchema : FieldSchemaBase<double, double?>
{
    protected static readonly Random Random = new();

    public DoubleFieldSchema(
        string name = nameof(Double),
        string displayName = "Real Number",
        double minLimit = double.MinValue,
        double maxLimit = double.MaxValue)
            : base(name, displayName, typeof(double))
    {
        MinLimit = minLimit;
        MaxLimit = maxLimit;
    }

    protected override double GetAboveMaxLimitValue()
        => MaxLimit is null or double.MaxValue
            ? double.MaxValue
            : MaxLimit.Value + 1;

    protected override double GetBelowMinLimitValue()
        => MinLimit is null or double.MinValue
            ? double.MinValue
            : MinLimit.Value - 1;

    protected override double GetMinLimitValue()
        => MinLimit is null or double.MinValue
            ? double.MinValue
            : MinLimit.Value;

    protected override double GetMaxLimitValue()
        => MaxLimit is null or double.MaxValue
            ? double.MaxValue
            : MaxLimit.Value;

    protected override double GetRandomInvalidValue()
    {
        throw new NotImplementedException();
    }

    protected override double GetRandomValidValue()
        => Random.NextDouble() * GetMaxLimitValue() - GetMaxLimitValue() / 2;

    protected override string GetWrongTypeValue() => "not-a-number";
    
    
    public override string? GetValueAsString(FieldScenarioKind kind)
    {
        return kind switch
        {
            FieldScenarioKind.Empty => GetEmptyValue(),
            FieldScenarioKind.Whitespace => GetWhitespaceValue(),
            FieldScenarioKind.WrongType => GetWrongTypeValue(),
            _ => ((double?)GetValue(kind))?.ToString(CultureInfo.InvariantCulture),
        };
    }
}