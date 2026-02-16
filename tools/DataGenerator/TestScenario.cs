using GcValidationPlayground.DataGenerator.CommonSchemas;

namespace GcValidationPlayground.DataGenerator;

/// <summary>
/// Describes one test data set: either the global "valid" set or one invalid/valid per-field scenario.
/// </summary>
public sealed record TestScenario(
    bool IsValid,
    string FolderName,
    string? TargetFileName,
    Dictionary<string, FieldScenarioKind>? CustomFields);
