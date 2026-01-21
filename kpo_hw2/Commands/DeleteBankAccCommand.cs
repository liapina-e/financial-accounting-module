using kpo_hw2.Commands.DomainReposytory;

namespace kpo_hw2.Commands;

public class DeleteBankAccCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly int _id;
    private BankAccount? _account;

    public DeleteBankAccCommand(IDomainModel domain, int id)
    {
        _domain = domain;
        _id = id;
    }
    
    public void Execute()
    {
        _account = _domain.GetAccount(_id);
        if (_account == null)
        {
            Console.WriteLine("Счет не найден.");
            return;
        }
        
        _domain.RemoveAccount(_id);
        Console.WriteLine($"Счет {_account.Name} с ID {_id} удален.");
    }
    
    public void Undo()
    {
        if (_account != null)
        {
            _domain.AddAccount(_account);
            Console.WriteLine($"Удаление счета {_account.Name} отменено.");
        }
    }
}