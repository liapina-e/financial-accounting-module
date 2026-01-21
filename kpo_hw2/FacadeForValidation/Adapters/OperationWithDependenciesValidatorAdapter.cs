namespace kpo_hw2.FacadeForValidation;

public class OperationWithDependenciesValidatorAdapter : IValidator<Operation>
{
    private readonly ValidationFacade _facade;
    private readonly BankAccount _bankAccount;
    private readonly Category _category;

    public OperationWithDependenciesValidatorAdapter(ValidationFacade facade, BankAccount bankAccount, Category category)
    {
        _facade = facade;
        _bankAccount = bankAccount;
        _category = category;
    }
    
    public ValidationResult Validate(Operation entity)
    {
        return _facade.ValidateOperationWithDependencies(entity, _bankAccount, _category);
    }
}