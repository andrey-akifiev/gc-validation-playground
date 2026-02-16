namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public abstract class FieldSchemaBase<TData, TDataLimit>
    : IFieldSchema
{
    public string DisplayName { get; init; }
    
    public string Name { get; }
    
    public Type Type { get; }
    
    public bool IsOptional { get; init; }
    
    public bool IsNullable { get; init; }
    
    public bool IsEmptyOrWhitespace { get; init; }
    
    public TDataLimit? MinLimit { get; init; }
    
    public TDataLimit? MaxLimit { get; init; }
    
    public string[] WhitespaceValues { get; init; } = [" "];

    public bool HasMinLimit => MinLimit is not null;
    public bool HasMaxLimit => MaxLimit is not null;

    protected FieldSchemaBase(string name, string? displayName, Type type)
    {
        DisplayName = displayName ?? name;
        Name = name;
        Type = type;
    }

    protected abstract TData? GetAboveMaxLimitValue();
    
    protected abstract TData? GetBelowMinLimitValue();
    
    protected virtual string? GetEmptyValue() => string.Empty;
    
    protected abstract TData? GetMinLimitValue();

    protected abstract TData? GetMaxLimitValue();

    protected virtual TData? GetNullValue() => (TData?)(object?)null;

    protected abstract TData GetRandomInvalidValue();

    protected abstract TData GetRandomValidValue();

    protected virtual TData? GetValidValue()
        => GetRandomValidValue();
    
    protected virtual string GetWhitespaceValue() => WhitespaceValues.Length > 0 ? WhitespaceValues[0] : " ";

    protected virtual string GetWrongTypeValue() => "invalid";

    public virtual object? GetValue(FieldScenarioKind kind)
    {
        return kind switch
        {
            FieldScenarioKind.Valid => GetValidValue(),
            FieldScenarioKind.Null => null,
            FieldScenarioKind.Empty => null,
            FieldScenarioKind.Whitespace => null,
            FieldScenarioKind.MinLimit => GetMinLimitValue(),
            FieldScenarioKind.BelowMinLimit => GetBelowMinLimitValue(),
            FieldScenarioKind.MaxLimit => GetMaxLimitValue(),
            FieldScenarioKind.AboveMaxLimit => GetAboveMaxLimitValue(),
            FieldScenarioKind.WrongType => null,
            FieldScenarioKind.Missed => null,
            _ => GetValidValue()
        };
    }

    public virtual string? GetValueAsString(FieldScenarioKind kind)
    {
        return kind switch
        {
            FieldScenarioKind.Empty => GetEmptyValue(),
            FieldScenarioKind.Whitespace => GetWhitespaceValue(),
            FieldScenarioKind.WrongType => GetWrongTypeValue(),
            _ => GetValue(kind)?.ToString(),
        };
    }
}