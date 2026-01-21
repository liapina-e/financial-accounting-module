using kpo_hw2.Commands.DomainReposytory;
using kpo_hw2.FacadeForValidation;
using kpo_hw2.Factory;

namespace kpo_hw2.Commands;

public class CreateOperationCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly IFactory<Operation> _factory;
    private readonly int _id;
    private readonly string _type;
    private readonly BankAccount _bankAccount;
    private readonly decimal _amount;
    private readonly DateTime _date;
    private readonly Category _category;
    private readonly string? _description;
    private Operation? _operation;

    public CreateOperationCommand(IDomainModel domain, IFactory<Operation> factory, int id, string type, BankAccount bankAccount, 
        decimal amount, DateTime date, Category category, string? description = null)
    {
        _domain = domain;
        _factory = factory;
        _id = id;
        _type = type;
        _bankAccount = bankAccount;
        _amount = amount;
        _date = date;
        _category = category;
        _description = description;
    }
    
    public void Execute()
    {
        if (_domain.GetOperation(_id) != null)
        {
            Console.WriteLine("Операция с таким ID уже существует.");
            return;
        }
        
        try
        {
            _operation = _factory.Create(_id, _type, _bankAccount, _amount, _date, _category, _description);
            _domain.AddOperation(_operation);
            
            Console.WriteLine($"Операция с ID {_operation.Id} создана.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка создания операции: {ex.Message}");
        }
    }
    
    public void Undo()
    {
        if (_operation != null)
        {
            _domain.RemoveOperation(_operation.Id);
            Console.WriteLine($"Создание операции отменено.");
        }
    }
}