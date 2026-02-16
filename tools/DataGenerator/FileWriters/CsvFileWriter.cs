using System.Reflection;
using System.Text;
using GcValidationPlayground.DataGenerator.CommonSchemas;

namespace GcValidationPlayground.DataGenerator.FileWriters;

public class CsvFileWriter : IFileWriter
{
    private const int RowBatchSize = 100;

    private readonly FileWriterOptions _options;

    public CsvFileWriter(FileWriterOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }
    
    public async Task WriteFileAsync(string filePath, FileSchema fileSchema, TestScenario scenario, int rowCount)
    {
        await using var writer = new StreamWriter($"{filePath}.csv", false, new UTF8Encoding(false));
        
        int rowFileIdx = 0;
        int rowBatchIdx = 0;

        string[]? missedColumns = scenario
            .CustomFields
            ?.Where(cf => cf.Value == FieldScenarioKind.Missed)
            .Select(cf => cf.Key)
            .ToArray();

        PropertyInfo[] entityProps = fileSchema.EntitySchema.Type!.GetProperties();

        IEnumerable<string> columnNames =
            missedColumns is { Length: > 0 }
                ? fileSchema.EntitySchema.FieldNames.Where(fn => !missedColumns.Contains(fn))
                : fileSchema.EntitySchema.FieldNames;
        
        await writer
            .WriteLineAsync(string.Join(",", columnNames))
            .ConfigureAwait(false);
        
        StringBuilder rowBatch = new ();
        
        while (rowFileIdx < rowCount)
        {
            object? currentValue = fileSchema.EntitySchema.GetValue(scenario.CustomFields);
            List<string?> currentValues = 
                (from fieldName in fileSchema.EntitySchema.FieldNames
                where scenario.CustomFields == null 
                      || !scenario.CustomFields.Any((cf)
                          => cf.Key == fieldName && cf.Value == FieldScenarioKind.Missed)
                select EscapeCsv(entityProps
                    .First(prop => prop.Name == fieldName)
                    .GetValue(currentValue)
                    ?.ToString()
                    ?? string.Empty))
                .ToList();

            rowBatch.AppendLine(string.Join(",", currentValues));
            
            rowFileIdx++;
            rowBatchIdx++;
            
            if (rowBatchIdx >= RowBatchSize)
            {
                await writer
                    .WriteLineAsync(rowBatch.ToString())
                    .ConfigureAwait(false);
                
                rowBatch.Clear();
                rowBatchIdx = 0;
            }
        }
        
        await writer
            .WriteLineAsync(rowBatch.ToString())
            .ConfigureAwait(false);
    }
    
    private static string EscapeCsv(string value)
    {
        if (value.Length == 0) return value;
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}