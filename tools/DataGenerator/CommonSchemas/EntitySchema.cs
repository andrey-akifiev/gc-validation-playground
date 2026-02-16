namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public abstract class EntitySchema
{
    public string? Name { get; init; }
    
    public Type? Type { get; init; }
    
    public bool IsOptional { get; set; }
    
    public bool IsNullable { get; set; }

    public string[] FieldNames => Fields
        ?.Select(f => f.Key)
        .ToArray()
        ?? Array.Empty<string>();
    
    public Dictionary<string, IFieldSchema>? Fields { get; init; }

    public abstract object? GetValue(Dictionary<string, FieldScenarioKind>? customFields = null);

    public string? GetValueAsString(FieldScenarioKind kind)
    {
        throw new NotImplementedException();
    }
}