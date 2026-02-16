namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class AlphaNum50FieldSchema(string name, int minLength = 3)
    : AlphaNumFieldSchema(name, minLength, 50);