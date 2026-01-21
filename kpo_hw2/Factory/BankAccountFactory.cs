using kpo_hw2.FacadeForValidation;

namespace kpo_hw2.Factory;

public class BankAccountFactory : IFactory<BankAccount>
{
    private readonly IValidator<BankAccount> _validator;

    public BankAccountFactory(IValidator<BankAccount> validator)
    {
        this._validator = validator;
    }
    
    public BankAccount Create(params object[] parametrs)
    {
        if (parametrs.Length < 3)
        {
            throw new ArgumentException("Необходимо передать: id, name, balance");
        }
        
        int id = (int)parametrs[0];
        string name = (string)parametrs[1];
        decimal balance = (decimal)parametrs[2];
        
        BankAccount bankAccount = new BankAccount(id, name, balance);
        
        ValidationResult result = _validator.Validate(bankAccount);
        
        if (!result.IsValid)
        {
            throw new ArgumentException($"Ошибки валидации счета: {result.ToString()}");
        }
        
        return bankAccount;
    }
}