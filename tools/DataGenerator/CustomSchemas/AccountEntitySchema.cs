using System.Reflection;

using GcValidationPlayground.DataGenerator.CommonSchemas;
using GcValidationPlayground.DataGenerator.Models;
using GcValidationPlayground.DataGenerator.Repositories;

namespace GcValidationPlayground.DataGenerator.CustomSchemas;

public class AccountEntitySchema : EntitySchema
{
    private readonly AccountsRepository? _accountsProvider;

    public AccountEntitySchema(AccountsRepository? accountsProvider)
    {
        _accountsProvider = accountsProvider;
        Name = nameof(AccountEntitySchema);
        Type = typeof(Account);
        Fields = new Dictionary<string, IFieldSchema>
        {
            { nameof(Account.AccNumber), new AlphaNum15FieldSchema() },
            { nameof(Account.POLICYTERMNUMBER), new AlphaNum15FieldSchema() },
            { nameof(Account.EXPOSURETYPECOVERED), new PositiveIntFieldSchema() },
            { nameof(Account.LOB), new AlphaNum15FieldSchema() },
            { nameof(Account.PolInceptDate), new DateTimeFieldSchema() },
            { nameof(Account.PolExpireDate), new DateTimeFieldSchema() },
            { nameof(Account.LayerAttachment), new PositiveLongFieldSchema() },
            { nameof(Account.LayerLimit), new PositiveLongFieldSchema() },
            { nameof(Account.PolDed), new PositiveLongFieldSchema() },
            { nameof(Account.CedantName), new AlphaNum15FieldSchema() },
            { nameof(Account.PolNumber), new AlphaNum15FieldSchema() },
            { nameof(Account.Perils), new AlphaNum15FieldSchema() },
        };
    }
    
    public override object? GetValue(Dictionary<string, FieldScenarioKind>? customFields = null)
    {
        Account account = new();
        
        PropertyInfo[] props = Type!.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        
        foreach (PropertyInfo prop in props)
        {
            IFieldSchema? fieldSchema = null;
            if (Fields != null && !Fields.TryGetValue(prop.Name, out fieldSchema))
            {
                prop.SetValue(account, null);
                continue;
            }

            if (customFields != null
                && customFields.TryGetValue(prop.Name, out var fieldScenarioKind))
            {
                object? customFieldValue = fieldSchema?.GetValue(fieldScenarioKind);
                prop.SetValue(account, customFieldValue);
                continue;
            }
            
            object? fieldValue = fieldSchema?.GetValue(FieldScenarioKind.Valid);
            prop.SetValue(account, fieldValue);

            if (prop.Name == nameof(Account.AccNumber))
            {
                _accountsProvider?.Add((string) fieldValue!);
            }
        }

        return account;
    }
}