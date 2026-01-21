namespace kpo_hw2.FacadeForValidation;

public class BankAccountValidatorAdapter : IValidator<BankAccount>
{
    private readonly ValidationFacade _facade;

    public BankAccountValidatorAdapter(ValidationFacade facade)
    {
        _facade = facade;
    }
    
    public ValidationResult Validate(BankAccount account)
    {
        return _facade.ValidateBankAccount(account);
    }
}
