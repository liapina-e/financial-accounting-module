namespace kpo_hw2.Commands.DomainReposytory;

public class DomainRepository : IDomainModel
{
    private readonly Dictionary<int, BankAccount> _accounts = new();
    private readonly Dictionary<int, Category> _categories = new();
    private readonly Dictionary<int, Operation> _operations = new();

    public Dictionary<int, BankAccount> BankAccounts => _accounts;
    public Dictionary<int, Category> Categories => _categories;
    public Dictionary<int, Operation> Operations => _operations;

    public void AddAccount(BankAccount account)
    {
        _accounts[account.Id] = account;
    }

    public void EditAccount(BankAccount account)
    {
        if (_accounts.ContainsKey(account.Id))
        {
            _accounts[account.Id] = account;
        }
    }

    public void RemoveAccount(int id)
    {
        _accounts.Remove(id);
    }

    public BankAccount? GetAccount(int id)
    {
        _accounts.TryGetValue(id, out var account);
        return account;
    }

    public IEnumerable<BankAccount> GetAllAccounts() => _accounts.Values;

    // --- Categories ---
    public void AddCategory(Category category)
    {
        _categories[category.Id] = category;
    }

    public void EditCategory(Category category)
    {
        if (_categories.ContainsKey(category.Id))
        {
            _categories[category.Id] = category;
        }
    }

    public void RemoveCategory(int id)
    {
        _categories.Remove(id);
    }

    public Category? GetCategory(int id)
    {
        _categories.TryGetValue(id, out var category);
        return category;
    }

    public IEnumerable<Category> GetAllCategories() => _categories.Values;

    public void AddOperation(Operation operation)
    {
        _operations[operation.Id] = operation;

        BankAccount? account = GetAccount(operation.BankAccountId); 
        if (account != null)
        {
            if (operation.Type == "доход") 
            {
                account.Balance += operation.Amount;
            }
            else if (operation.Type == "расход")
            {
                account.Balance -= operation.Amount;
            }
        }
    }

    public void EditOperation(Operation operation)
    {
        if (_operations.ContainsKey(operation.Id))
        {
            Operation oldOperation = _operations[operation.Id];
            BankAccount? account = GetAccount(oldOperation.BankAccountId);
            if (account != null)
            {
                if (oldOperation.Type == "доход")
                {
                    account.Balance -= oldOperation.Amount;
                }
                else if (oldOperation.Type == "расход")
                {
                    account.Balance += oldOperation.Amount;
                }
            }

            _operations[operation.Id] = operation;
            
            account = GetAccount(operation.BankAccountId);
            if (account != null)
            {
                if (operation.Type == "доход")
                {
                    account.Balance += operation.Amount;
                }
                else if (operation.Type == "расход")
                {
                    account.Balance -= operation.Amount;
                }
            }
        }
    }

    public void RemoveOperation(int id)
    {
        if (_operations.TryGetValue(id, out var operation))
        {
            BankAccount? account = GetAccount(operation.BankAccountId);
            if (account != null)
            {
                if (operation.Type == "доход")
                {
                    account.Balance -= operation.Amount;
                }
                else if (operation.Type == "расход")
                {
                    account.Balance += operation.Amount;
                }
            }
            _operations.Remove(id);
        }
    }

    public Operation? GetOperation(int id)
    {
        _operations.TryGetValue(id, out var operation);
        return operation;
    }

    public IEnumerable<Operation> GetAllOperations() => _operations.Values;

    public decimal RecalculateBalance(int accountId)
    {
        BankAccount? account = GetAccount(accountId);
        if (account == null) return 0;

        decimal newBalance = 0;
        List<Operation> operations = _operations.Values
            .Where(op => op.BankAccountId == accountId)
            .ToList();

        foreach (Operation operation in operations)
        {
            if (operation.Type == "доход")
            {
                newBalance += operation.Amount;
            }
            else if (operation.Type == "расход")
            {
                newBalance -= operation.Amount;
            }
        }

        account.Balance = newBalance;
        return newBalance;
    }
}