namespace kpo_hw2.Commands.DomainReposytory;

public interface IDomainModel
{
    void AddAccount(BankAccount account);
    void RemoveAccount(int id);
    void EditAccount(BankAccount account);
    BankAccount? GetAccount(int id);
    IEnumerable<BankAccount> GetAllAccounts();

    void AddCategory(Category category);
    void RemoveCategory(int id); 
    void EditCategory(Category category);
    Category? GetCategory(int id);
    IEnumerable<Category> GetAllCategories();

    void AddOperation(Operation operation);
    void RemoveOperation(int id); 
    void EditOperation(Operation operation);
    Operation? GetOperation(int id);
    IEnumerable<Operation> GetAllOperations();

    decimal RecalculateBalance(int accountId);

    Dictionary<int, BankAccount> BankAccounts { get; }
    Dictionary<int, Category> Categories { get; }
    Dictionary<int, Operation> Operations { get; }
}