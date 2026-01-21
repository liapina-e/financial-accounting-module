namespace kpo_hw2.FacadeForValidation;

public class BankAccountValidator : IValidator<BankAccount>
{
    private ValidationResult _result;
    
    public BankAccountValidator()
    {
        _result = new ValidationResult();
    }
    private void ValidateName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            _result.AddError("Имя счета не может быть пустым.");
        }
    }

    private void ValidateBalance(decimal balance)
    {
        if (balance < 0)
        {
            _result.AddError("Баланс должен быть положительным.");
        }
    }

    public ValidationResult Validate(BankAccount account)
    {
        _result = new ValidationResult();
        ValidateName(account.Name);
        ValidateBalance(account.Balance);
        return _result;
    }
}