namespace GcValidationPlayground.DataGenerator.FileWriters;

public class FileWriterOptions(string RootFolderPath)
{
    public string? ValidFolderPath { get; set; }
    public string? InvalidFolderPath { get; set; }
}