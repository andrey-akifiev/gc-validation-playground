using System.Reflection;
using GcValidationPlayground.DataGenerator.CommonSchemas;
using GcValidationPlayground.DataGenerator.Models;
using GcValidationPlayground.DataGenerator.Repositories;

namespace GcValidationPlayground.DataGenerator.CustomSchemas;

public class LocationEntitySchema : EntitySchema
{
    private readonly AccountsRepositoryCursor _accountsRepository;
    private readonly IEnumerator<Address>? _addressesRepository;
    
    public LocationEntitySchema(AccountsRepositoryCursor accountsRepository, AddressesRepository addressesRepository)
    {
        _accountsRepository = accountsRepository;
        _addressesRepository = addressesRepository.GetEnumerator();
        Name = nameof(LocationEntitySchema);
        Type = typeof(Location);
        Fields = new Dictionary<string, IFieldSchema>
        {
            { nameof(Location.AccNumber), new AlphaNum15FieldSchema() },
            { nameof(Location.LocNumber), new AlphaNum15FieldSchema() },
            { nameof(Location.StreetAddress), new AlphaNum15FieldSchema() },
            { nameof(Location.City), new AlphaNum15FieldSchema() },
            { nameof(Location.Area), new AlphaNum15FieldSchema() },
            { nameof(Location.PostalCode), new AlphaNum15FieldSchema() },
            { nameof(Location.CountryCode), new AlphaNumFieldSchema(maxLimit: 3) },
            { nameof(Location.Latitude), new LatitudeFieldSchema() },
            { nameof(Location.Longitude), new LongitudeFieldSchema() },
            { nameof(Location.NumberOfEmployees), new PositiveIntFieldSchema() },
            { nameof(Location.AnnualPayroll), new PositiveDoubleFieldSchema() },
            { nameof(Location.MaxNumOfEmployees), new PositiveIntFieldSchema() },
        };
    }
    
    public override object? GetValue(Dictionary<string, FieldScenarioKind>? customFields = null)
        => GetValue(customFields, true);

    public object? GetValue(Dictionary<string, FieldScenarioKind>? customFields, bool isPropertyOnly)
    {
        Location location = new();
        
        PropertyInfo[] props = Type!.GetProperties();
        
        Address? address = GetNextAddress();
        
        foreach (PropertyInfo prop in props)
        {
            IFieldSchema? fieldSchema = null;
            if (Fields != null && !Fields.TryGetValue(prop.Name, out fieldSchema))
            {
                prop.SetValue(location, null);
                continue;
            }

            if (customFields != null
                && customFields.TryGetValue(prop.Name, out var fieldScenarioKind))
            {
                object? customFieldValue = fieldSchema?.GetValue(fieldScenarioKind);
                prop.SetValue(location, customFieldValue);
                continue;
            }

            switch (prop.Name)
            {
                case nameof(Location.AccNumber):
                    string accountNumber;
                    if (_accountsRepository!= null && _accountsRepository.TryGetNext(out accountNumber))
                    {
                    }
                    else
                    {
                        accountNumber =
                            fieldSchema
                                ?.GetValue(FieldScenarioKind.Valid)
                                ?.ToString()
                            ?? string.Empty;
                    }
                    
                    prop.SetValue(location, accountNumber);
                    continue;
                case nameof(Location.StreetAddress) when address != null:
                    prop.SetValue(location, address.Street);
                    continue;
                case nameof(Location.City) when address != null:
                    prop.SetValue(location, address.City);
                    continue;
                case nameof(Location.Area) when address != null:
                    prop.SetValue(location, address.Area);
                    continue;
                case nameof(Location.PostalCode) when address != null:
                    prop.SetValue(location, address.PostalCode);
                    continue;
                case nameof(Location.CountryCode) when address != null:
                    prop.SetValue(location, address.CountryCode);
                    continue;
                case nameof(Location.NumberOfEmployees) when !isPropertyOnly:
                case nameof(Location.AnnualPayroll) when !isPropertyOnly:
                case nameof(Location.MaxNumOfEmployees) when !isPropertyOnly:
                    prop.SetValue(location, null);
                    continue;
                default:
                {
                    object? fieldValue = fieldSchema?.GetValue(FieldScenarioKind.Valid);
                    prop.SetValue(location, fieldValue);
                    break;
                }
            }
        }
        
        return location;
    }

    private Address? GetNextAddress()
    {
        if (_addressesRepository is null)
        {
            return null;
        }
        
        Address result = _addressesRepository.Current;
        
        if (!_addressesRepository.MoveNext())
        {
            _addressesRepository.Reset();
        }
        
        return result;
    }
}