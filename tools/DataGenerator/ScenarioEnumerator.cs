using GcValidationPlayground.DataGenerator.CommonSchemas;

namespace GcValidationPlayground.DataGenerator;

public static class ScenarioEnumerator
{
    /// <summary>
    /// Enumerates all test scenarios: one global valid plus per-file, per-field valid/invalid scenarios.
    /// </summary>
    public static IEnumerable<TestScenario> EnumerateAll(IReadOnlyList<FileSchema> fileSchemas)
    {
        // 1. Global valid: all files, all fields valid
        yield return new TestScenario(
            IsValid: true,
            FolderName: "valid",
            TargetFileName: null,
            CustomFields: null);

        // STAGE #1: Generate generic invalid data sets
        foreach (FileSchema fileSchema in fileSchemas)
        {
            if (fileSchema.EntitySchema.Fields == null)
            {
                continue;
            }
            
            foreach ((string fieldName, IFieldSchema fieldSchema) in fileSchema.EntitySchema.Fields)
            {
                foreach (FieldScenarioKind fieldScenarioKind in Enum.GetValuesAsUnderlyingType<FieldScenarioKind>())
                {
                    yield return new TestScenario(
                        false,
                        $"{fileSchema.FileNameWithoutExtension}-{fieldName}-{fieldScenarioKind}",
                        fileSchema.FileName,
                        new Dictionary<string, FieldScenarioKind>
                        {
                            { fieldName, fieldScenarioKind },
                        });
                }
            }
        }
    }
}