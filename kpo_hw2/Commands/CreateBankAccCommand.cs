using System.ComponentModel.DataAnnotations;
using kpo_hw2.Commands.DomainReposytory;
using kpo_hw2.FacadeForValidation;
using kpo_hw2.Factory;
using kpo_hw2.WorkingWithFiles.ImportFromFiles;
using ValidationResult = kpo_hw2.FacadeForValidation.ValidationResult;

namespace kpo_hw2.Commands;

public class CreateBankAccCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly IFactory<BankAccount> _factory;
    private readonly int _id;
    private readonly string _name;
    private readonly decimal _balance;
    private BankAccount? _account;

    public CreateBankAccCommand(IDomainModel domain, IFactory<BankAccount> factory,
        int id, string name, decimal balance)
    {
        _domain = domain;
        _factory = factory;
        _id = id;
        _name = name;
        _balance = balance;
    }

    public void Execute()
    {
        if (_domain.GetAccount(_id) != null)
        {
            Console.WriteLine("Счет с таким ID уже существует.");
            return;
        }

        try
        {
            _account = _factory.Create(_id, _name, _balance);
            _domain.AddAccount(_account);
            Console.WriteLine($"Счет {_name} с ID {_id} создан. Баланс: {_balance} руб.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка создания счета: {ex.Message}");
        }
    }

    public void Undo()
    {
        if (_account != null)
        {
            _domain.RemoveAccount(_account.Id);
            Console.WriteLine($"Создание счета {_name} отменено.");
        }
    }
}