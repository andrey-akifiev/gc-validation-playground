namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class PositiveIntFieldSchema()
    : IntFieldSchema(nameof(PositiveIntFieldSchema), minLimit: 0);