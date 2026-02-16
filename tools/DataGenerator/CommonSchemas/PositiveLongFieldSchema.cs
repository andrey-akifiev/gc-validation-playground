namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class PositiveLongFieldSchema()
    : LongFieldSchema(nameof(PositiveLongFieldSchema), minLimit: 0);