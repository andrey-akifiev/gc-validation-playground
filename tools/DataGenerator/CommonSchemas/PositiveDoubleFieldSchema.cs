namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class PositiveDoubleFieldSchema(
    string name = nameof(PositiveDoubleFieldSchema),
    double minLimit = 0.0d)
        : DoubleFieldSchema(name, "Positive Real Number", minLimit);