namespace GcValidationPlayground.DataGenerator.CommonSchemas;

public class FileSchema
{
    public string FileName { get; }

    public string FileNameWithoutExtension { get; }
    
    public EntitySchema EntitySchema { get; }

    public FileSchema(string fileName, EntitySchema entitySchema)
    {
        FileName = fileName;
        FileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
        EntitySchema = entitySchema;
    }
}