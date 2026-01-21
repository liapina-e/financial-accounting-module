using kpo_hw2.FacadeForValidation;

namespace kpo_hw2.Factory;

public class OperationFactory : IFactory<Operation>
{
    private readonly IValidator<Operation> _basicValidator;
    private readonly IValidator<Operation> _hardValidator;

    public OperationFactory(IValidator<Operation> basicValidator, IValidator<Operation> hardValidator)
    {
        _basicValidator = basicValidator;
        _hardValidator = hardValidator;
    }

    public Operation Create(params object[] parametrs)
    {
        if (parametrs.Length < 6)
        {
            throw new ArgumentException("Необходимо передать: id, type, bankAccountId, amount, date, categoryId");
        }
        
        int id = (int)parametrs[0];
        string type = (string)parametrs[1];
        BankAccount bankAccount = (BankAccount)parametrs[2];
        decimal amount = (decimal)parametrs[3];
        DateTime date = (DateTime)parametrs[4];
        Category category = (Category)parametrs[5];
        string description = parametrs.Length > 6 ? (string)parametrs[6] : null;
        
        Operation operation = new Operation(id, type, bankAccount, amount, date, category, description);

        ValidationResult result1 = _basicValidator.Validate(operation);
        if (!result1.IsValid)
        {
            throw new ArgumentException($"Ошибки валидации счета: {result1.ToString()}");
        }
        
        ValidationResult result2 = _hardValidator.Validate(operation);
        if (!result2.IsValid)
        {
            throw new ArgumentException($"Ошибки валидации счета: {result2.ToString()}");
        }
        
        return operation;
    }
}