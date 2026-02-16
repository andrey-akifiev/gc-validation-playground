namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public interface IFieldSchema
{
    string Name { get; }
    Type Type { get; }
    bool IsOptional { get; }
    bool IsNullable { get; }
    bool IsEmptyOrWhitespace { get; }
    bool HasMinLimit { get; }
    bool HasMaxLimit { get; }
    object? GetValue(FieldScenarioKind kind);
    string? GetValueAsString(FieldScenarioKind kind);
}