namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class AlphaNum200FieldSchema(string name, int minLength = 3)
    : AlphaNumFieldSchema(name, minLength, 200);