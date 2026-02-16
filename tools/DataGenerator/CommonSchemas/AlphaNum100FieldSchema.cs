namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class AlphaNum100FieldSchema(string name, int minLength = 1)
    : AlphaNumFieldSchema(name, minLength, 100);