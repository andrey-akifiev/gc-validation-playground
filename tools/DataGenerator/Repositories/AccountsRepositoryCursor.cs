namespace GcValidationPlayground.DataGenerator.Repositories;

public class AccountsRepositoryCursor
{
    private readonly AccountsRepository _accountsRepository;

    private int _readIndex = 0;
    
    public AccountsRepositoryCursor(AccountsRepository accountsRepository)
    {
        _accountsRepository = accountsRepository
                              ?? throw new ArgumentNullException(nameof(accountsRepository));
    }
    
    public bool TryGetNext(out string? item)
    {
        if (_accountsRepository.TryGetAt(_readIndex, out item))
        {
            _readIndex++;
            return true;
        }

        item = null;
        return false;
    }
}