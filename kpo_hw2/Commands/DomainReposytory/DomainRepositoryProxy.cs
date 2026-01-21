namespace kpo_hw2.Commands.DomainReposytory;

public class DomainRepositoryProxy : IDomainModel
{
    private readonly IDomainModel _realRepository;
    private readonly Dictionary<int, BankAccount> _accountCache = new();
    private readonly Dictionary<int, Category> _categoryCache = new();
    private readonly Dictionary<int, Operation> _operationCache = new();

    public DomainRepositoryProxy(IDomainModel realRepository)
    {
        _realRepository = realRepository;
    }

    public Dictionary<int, BankAccount> BankAccounts => _realRepository.BankAccounts;
    public Dictionary<int, Category> Categories => _realRepository.Categories;
    public Dictionary<int, Operation> Operations => _realRepository.Operations;

    public void AddAccount(BankAccount account)
    {
        _realRepository.AddAccount(account);
        _accountCache[account.Id] = account; 
        Console.WriteLine($"Добавлен счёт: {account.Name}.");
    }

    public void RemoveAccount(int id)
    {
        _realRepository.RemoveAccount(id);
        _accountCache.Remove(id);
        Console.WriteLine($"Удалён счёт c ID {id}.");
    }

    public void EditAccount(BankAccount account)
    {
        _realRepository.EditAccount(account);
        _accountCache[account.Id] = account;
        Console.WriteLine($"Обновлён счёт: {account.Name}");
    }

    public BankAccount? GetAccount(int id)
    {
        if (_accountCache.TryGetValue(id, out BankAccount? cached))
        {
            Console.WriteLine($"Получен счёт ID c {id} из кэша.");
            return cached;
        }

        BankAccount? account = _realRepository.GetAccount(id);
        if (account != null)
        {
            _accountCache[id] = account;
            Console.WriteLine($"Получен счёт c ID {id} из репозитория.");
        }
        return account;
    }

    public IEnumerable<BankAccount> GetAllAccounts() => _realRepository.GetAllAccounts();

    public void AddCategory(Category category)
    {
        _realRepository.AddCategory(category);
        _categoryCache[category.Id] = category;
        Console.WriteLine($"Добавлена категория {category.Name}");
    }

    public void RemoveCategory(int id)
    {
        _realRepository.RemoveCategory(id);
        _categoryCache.Remove(id);
        Console.WriteLine($"Удалена категория c ID {id}");
    }

    public void EditCategory(Category category)
    {
        _realRepository.EditCategory(category);
        _categoryCache[category.Id] = category;
        Console.WriteLine($"Обновлена категория {category.Name}");
    }

    public Category? GetCategory(int id)
    {
        if (_categoryCache.TryGetValue(id, out Category? cached))
        {
            Console.WriteLine($"Получена категория c ID {id} из кэша.");
            return cached;
        }

        Category? category = _realRepository.GetCategory(id);
        if (category != null)
        {
            _categoryCache[id] = category;
            Console.WriteLine($"Получена категория c ID {id} из репозитория.");
        }
        return category;
    }

    public IEnumerable<Category> GetAllCategories() => _realRepository.GetAllCategories();

    public void AddOperation(Operation operation)
    {
        _realRepository.AddOperation(operation);
        _operationCache[operation.Id] = operation;
        Console.WriteLine($"Добавлена операция  c ID {operation.Id}");
    }

    public void RemoveOperation(int id)
    {
        _realRepository.RemoveOperation(id);
        _operationCache.Remove(id);
        Console.WriteLine($"Удалена операция c ID {id}.");
    }

    public void EditOperation(Operation operation)
    {
        _realRepository.EditOperation(operation);
        _operationCache[operation.Id] = operation;
        Console.WriteLine($"Обновлена операция c ID {operation.Id}.");
    }

    public Operation? GetOperation(int id)
    {
        if (_operationCache.TryGetValue(id, out Operation? cached))
        {
            Console.WriteLine($"Получена операция c ID {id} из кэша.");
            return cached;
        }

        Operation? operation = _realRepository.GetOperation(id);
        if (operation != null)
        {
            _operationCache[id] = operation;
            Console.WriteLine($"Получена операция c ID {id} из репозитория.");
        }
        return operation;
    }

    public IEnumerable<Operation> GetAllOperations() => _realRepository.GetAllOperations();

    public decimal RecalculateBalance(int accountId)
    {
        Console.WriteLine($"Пересчёт баланса для счёта c ID {accountId}.");
        return _realRepository.RecalculateBalance(accountId);
    }
}