namespace GcValidationPlayground.DataGenerator.Repositories;

public class AccountsRepository
{
    private readonly List<string> _accountNumbers = new();
    private readonly Lock _lock = new();

    public void Add(string accountNumber)
    {
        lock (_lock)
        {
            _accountNumbers.Add(accountNumber);
        }
    }

    internal bool TryGetAt(int index, out string? item)
    {
        lock (_lock)
        {
            if (index < _accountNumbers.Count)
            {
                item = _accountNumbers[index];
                return true;
            }
        }

        item = null;
        return false;
    }

    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _accountNumbers.Count;
            }
        }
    }
}