using GcValidationPlayground.DataGenerator.CommonSchemas;
using GcValidationPlayground.DataGenerator.Repositories;

namespace GcValidationPlayground.DataGenerator.CustomSchemas;

public class LocationsFileSchema : FileSchema
{
    public LocationsFileSchema(AccountsRepositoryCursor accountsRepository, AddressesRepository addressesRepository)
        : base("locations", new LocationEntitySchema(accountsRepository, addressesRepository))
    {
    }
}