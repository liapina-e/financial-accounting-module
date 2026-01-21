using kpo_hw2.Commands.DomainReposytory;
using kpo_hw2.FacadeForValidation;

namespace kpo_hw2.Commands;

public class EditBankAccComand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly int _id;
    private readonly string? _newName;
    private readonly decimal? _newBalance;
    private BankAccount? _oldAccount;
    private BankAccount? _newAccount;

    public EditBankAccComand(IDomainModel domain, int id, string? newName = null, decimal? newBalance = null)
    {
        _domain = domain;
        _id = id;
        _newName = newName;
        _newBalance = newBalance;
    }
    
    public void Execute()
    {
        _oldAccount = _domain.GetAccount(_id);
        if (_oldAccount == null)
        {
            Console.WriteLine("Счет не найден.");
            return;
        }

        string updatedName = _newName ?? _oldAccount.Name;
        decimal updatedBalance = _newBalance ?? _oldAccount.Balance;
        
        _newAccount = new BankAccount(_id, updatedName, updatedBalance);
        _domain.EditAccount(_newAccount);

        if (_oldAccount == _newAccount)
        {
            Console.WriteLine($"Счет с ID {_id} не изменен (нет изменений).");
            return;
        }
        
        Console.WriteLine($"Счет с ID {_id} изменен.");
        
    }
    
    public void Undo()
    {
        if (_oldAccount != null && _newAccount != null)
        {
            _domain.EditAccount(_oldAccount);
            Console.WriteLine($"Изменения счета {_newAccount.Name} отменены.");
        }
    }
}