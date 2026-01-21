using kpo_hw2.Commands.DomainReposytory;
using kpo_hw2.FacadeForValidation;
using kpo_hw2.Factory;

namespace kpo_hw2.Commands;

public class EditOperationCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly IFactory<Operation> _factory;
    private readonly int _id;
    private readonly string? _newType;
    private readonly int? _newBankAccountId;
    private readonly decimal? _newAmount;
    private readonly DateTime? _newDate;
    private readonly int? _newCategoryId;
    private readonly string? _newDescription;
    private Operation? _oldOperation;
    private Operation? _newOperation;

    public EditOperationCommand(IDomainModel domain, IFactory<Operation> factory, int id, string? newType = null, int? newBankAccountId = null,
        decimal? newAmount = null, DateTime? newDate = null, int? newCategoryId = null, string? newDescription = null)
    {
        _domain = domain;
        _factory = factory;
        _id = id;
        _newType = newType;
        _newBankAccountId = newBankAccountId;
        _newAmount = newAmount;
        _newDate = newDate;
        _newCategoryId = newCategoryId;
        _newDescription = newDescription;
    }

    public void Execute()
    {
        _oldOperation = _domain.GetOperation(_id);
        if (_oldOperation == null)
        {
            Console.WriteLine("Операция не найдена.");
            return;
        }

        try
        {
            BankAccount account = _newBankAccountId.HasValue ? _domain.GetAccount(_newBankAccountId.Value) ?? _domain.GetAccount(_oldOperation.BankAccountId)!
                : _domain.GetAccount(_oldOperation.BankAccountId)!;

            Category category = _newCategoryId.HasValue ? _domain.GetCategory(_newCategoryId.Value) ?? _domain.GetCategory(_oldOperation.CategoryId)!
                : _domain.GetCategory(_oldOperation.CategoryId)!;

            _newOperation = _factory.Create(_id, _newType ?? _oldOperation.Type, account, _newAmount ?? _oldOperation.Amount,
                _newDate ?? _oldOperation.Date, category, _newDescription ?? _oldOperation.Description);

            _domain.EditOperation(_newOperation);
            Console.WriteLine($"Операция с ID {_id} изменена.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка обновления операции: {ex.Message}");
        }
    }

    public void Undo()
    {
        if (_oldOperation != null && _newOperation != null)
        {
            try
            {
                BankAccount? bankAccount = _domain.GetAccount(_oldOperation.BankAccountId);
                Category? category = _domain.GetCategory(_oldOperation.CategoryId);

                if (bankAccount != null && category != null)
                {
                    Operation operation = _factory.Create(
                        _oldOperation.Id, _oldOperation.Type, bankAccount, _oldOperation.Amount, _oldOperation.Date,
                        category, _oldOperation.Description);

                    _domain.EditOperation(operation);
                    Console.WriteLine($"Изменения операции отменены.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка отмены операции: {ex.Message}");
            }
        }
    }
}