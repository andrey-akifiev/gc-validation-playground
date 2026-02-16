using GcValidationPlayground.DataGenerator.CommonSchemas;
using GcValidationPlayground.DataGenerator.Repositories;

namespace GcValidationPlayground.DataGenerator.CustomSchemas;

public class AccountsFileSchema : FileSchema
{
    public AccountsFileSchema(AccountsRepository? accountsProvider)
        : base("accounts", new AccountEntitySchema(accountsProvider))
    {
    }
}