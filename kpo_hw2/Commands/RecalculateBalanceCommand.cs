using kpo_hw2.Commands.DomainReposytory;

namespace kpo_hw2.Commands;

public class RecalculateBalanceCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly int _accountId;
    private decimal _oldBalance;
    private BankAccount? _account;

    public RecalculateBalanceCommand(IDomainModel domain, int accountId)
    {
        _domain = domain;
        _accountId = accountId;
    }
    
    public void Execute()
    {
        _account = _domain.GetAccount(_accountId);
        if (_account == null)
        {
            Console.WriteLine("Счета с таким ID не существует.");
            return;
        }

        _oldBalance = _account.Balance;
        
        decimal newBalance = _domain.RecalculateBalance(_accountId);
        
        if (_oldBalance != newBalance)
        {
            Console.WriteLine($"Баланс счета {_account.Name} пересчитан.");
        }
        else
        {
            Console.WriteLine($"Баланс счета {_account.Name} корректный. Пересчета не требует.");
        }
    }
    
    public void Undo()
    {
        if (_account != null)
        {
            BankAccount bankAccount = new BankAccount(_account.Id, _account.Name, _oldBalance);
            _domain.EditAccount(bankAccount);
            
            Console.WriteLine($"Пересчет баланса отменен. Восстановлен баланс: {_oldBalance} руб.");
        }
    }
}