using System.Collections;
using GcValidationPlayground.DataGenerator.DataSources.AddressesSources;
using GcValidationPlayground.DataGenerator.Models;
using Microsoft.Extensions.Options;

namespace GcValidationPlayground.DataGenerator.Repositories;

public class AddressesRepository : IEnumerable<Address>
{
    private static readonly SemaphoreSlim SyncLock = new (1, 1);
    
    private readonly List<Address> _addresses = new ();
    private readonly AddressesRepositoryOptions _options;

    public AddressesRepository(AddressesRepositoryOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }
    
    public AddressesRepository(IOptions<AddressesRepositoryOptions> options)
    {
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
    }
    
    public IEnumerator<Address> GetEnumerator()
    {
        if (_addresses.Count == 0)
        {
            LoadAddresses();
        }
        
        return _addresses.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void LoadAddresses()
    {
        Task task = Task.Run(LoadAddressesAsync);
        Task.WaitAll(task);
    }
    
    private async Task LoadAddressesAsync()
    {
        await SyncLock.WaitAsync();

        if (_addresses.Count != 0)
        {
            return;
        }

        try
        {
            await foreach (Address address in await new AddressesSourcesFactory()
                               .GetAddressesSource(_options.Source!.Value)
                               .GetAddressesAsync(_options.SourceFileName!))
            {
                _addresses.Add(address);
            }
            
        }
        finally
        {
            SyncLock.Release();
        }
    }
}