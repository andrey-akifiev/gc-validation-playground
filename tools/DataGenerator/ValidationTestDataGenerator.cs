using GcValidationPlayground.DataGenerator.CommonSchemas;
using GcValidationPlayground.DataGenerator.FileWriters;

namespace GcValidationPlayground.DataGenerator;

public class ValidationTestDataGenerator
{
    private static readonly FileWritersFactory FileWritersFactory = new ();
    private const int DefaultRowCount = 1;
    private readonly string _outputRoot;
    private readonly IReadOnlyList<FileSchema> _fileSchemas;

    public ValidationTestDataGenerator(string outputRoot, IReadOnlyList<FileSchema> fileSchemas)
    {
        _outputRoot = outputRoot;
        _fileSchemas = fileSchemas;
    }

    public async Task GenerateAllAsync()
    {
        foreach (var scenario in ScenarioEnumerator.EnumerateAll(_fileSchemas))
        {
            await GenerateScenarioAsync(scenario, DefaultRowCount);
        }
    }

    public async Task GenerateScenarioAsync(TestScenario scenario, int rowCount = 1)
    {
        string parentDir = scenario.IsValid ? "valid" : "invalid";
        string scenarioDir = Path.Combine(_outputRoot, parentDir, scenario.FolderName);
        Directory.CreateDirectory(scenarioDir);

        foreach (var fileSchema in _fileSchemas)
        {
            string filePath = Path.Combine(scenarioDir, fileSchema.FileName);
            bool isTargetFile = fileSchema.FileName == scenario.TargetFileName;
            await FileWritersFactory
                .GetFileWriter(SupportedFileFormats.Csv, new FileWriterOptions(_outputRoot))
                .WriteFileAsync(filePath, fileSchema, scenario, rowCount)
                .ConfigureAwait(false);
        }
    }
}