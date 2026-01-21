namespace kpo_hw2.FacadeForValidation;

public class OperationValidatorAdapter : IValidator<Operation>
{
    private readonly ValidationFacade _facade;

    public OperationValidatorAdapter(ValidationFacade facade)
    {
        _facade = facade;
    }
    
    public ValidationResult Validate(Operation operation)
    {
        return _facade.ValidateOperation(operation);
    }
}