namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class AlphaNum15FieldSchema(
    string name = nameof(AlphaNum15FieldSchema),
    int minLength = 3)
    : AlphaNumFieldSchema(name, minLength, 15);