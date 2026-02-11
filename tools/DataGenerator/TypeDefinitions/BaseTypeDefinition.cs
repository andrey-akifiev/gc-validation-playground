namespace GcValidationPlayground.DataGenerator.TypeDefinitions;

public class BaseTypeDefinition
{
    protected const string AlphaNumericChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    protected static Random _random = new ();

    public BaseTypeDefinition(string name, Func<string> validValueFactory)
    {
        Name = name;
        ValidValueFactory = validValueFactory;
    }
    
    public string Name { get; }

    public Func<string> ValidValueFactory { get; }
    
    public static string GetRandomAlphaNumeric(int length)
    {
        char[] str = new char[length];
        for (int i = 0; i < length; i++)
        {
            str[i] = AlphaNumericChars[_random.Next(AlphaNumericChars.Length)];
        }
        
        return new string(str);
    }
}