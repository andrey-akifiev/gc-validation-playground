namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class LongitudeFieldSchema
    : DoubleFieldSchema
{
    public const double MaxLongitude = 180;
    public const double MinLongitude = -180;
    
    public LongitudeFieldSchema(
        string name = nameof(LongitudeFieldSchema),
        double minLimit = MinLongitude,
        double maxLimit = MaxLongitude)
            : base(name, "Longitude", minLimit, maxLimit)
    {
        if (minLimit is < MinLongitude or > MaxLongitude)
        {
            throw new ArgumentOutOfRangeException(nameof(minLimit));
        }

        if (maxLimit is < MinLongitude or > MaxLongitude)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLimit));
        }
    }
}