using GcValidationPlayground.DataGenerator.CommonSchemas;

namespace GcValidationPlayground.DataGenerator.FileWriters;

public enum SupportedFileFormats
{
    Csv,
    Json,
}

public interface IFileWriter
{
    public Task WriteFileAsync(string filePath, FileSchema fileSchema, TestScenario scenario, int rowCount);
}

public class FileWritersFactory
{
    public IFileWriter GetFileWriter(SupportedFileFormats fileFormats, FileWriterOptions options)
        => fileFormats switch
            {
                SupportedFileFormats.Csv => new CsvFileWriter(options),
                _ => throw new NotImplementedException(),
            };
}