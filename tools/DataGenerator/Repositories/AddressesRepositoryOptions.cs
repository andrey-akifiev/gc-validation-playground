using GcValidationPlayground.DataGenerator.DataSources.AddressesSources;

namespace GcValidationPlayground.DataGenerator.Repositories;

public class AddressesRepositoryOptions
{
    public string? City { get; set; }
    public AddressesSources? Source { get; set; }
    public string? SourceFileName { get; set; }
}