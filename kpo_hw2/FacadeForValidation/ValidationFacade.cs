namespace kpo_hw2.FacadeForValidation;

public class ValidationFacade
{
    private readonly BankAccountValidator _bankAccountValidator;
    private readonly CategoryValidator _categoryValidator;
    private readonly OperationValidator _operationValidator;

    public ValidationFacade()
    {
        _bankAccountValidator = new BankAccountValidator();
        _categoryValidator = new CategoryValidator();
        _operationValidator = new OperationValidator();
    }
    
    public ValidationResult ValidateBankAccount(BankAccount account)
    {
        return _bankAccountValidator.Validate(account);
    }

    public ValidationResult ValidateCategory(Category category)
    {
        return _categoryValidator.Validate(category);
    }

    public ValidationResult ValidateOperation(Operation operation)
    {
        return _operationValidator.Validate(operation);
    }
    
    public ValidationResult ValidateOperationWithDependencies(Operation operation, BankAccount bankAccount, Category category)
    {
        return _operationValidator.Validate(operation, bankAccount, category);
    }
}