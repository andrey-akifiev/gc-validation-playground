namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class LatitudeFieldSchema
    : DoubleFieldSchema
{
    public const double MinLatitude = -90;
    public const double MaxLatitude = 90;

    public LatitudeFieldSchema(
        string name = nameof(LatitudeFieldSchema),
        double minLimit = MinLatitude,
        double maxLimit = MaxLatitude)
            : base(name, "Latitude", minLimit, maxLimit)
    {
        if (minLimit is < MinLatitude or > MaxLatitude)
        {
            throw new ArgumentOutOfRangeException(nameof(minLimit));
        }

        if (maxLimit is < MinLatitude or > MaxLatitude)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLimit));
        }
    }
    
    protected override double GetRandomValidValue()
        => Random.NextDouble() * GetMaxLimitValue() * 2 - GetMaxLimitValue();
}