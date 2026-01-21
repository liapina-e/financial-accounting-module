namespace kpo_hw2.FacadeForValidation;

public class OperationValidator : IValidator<Operation>
{
    ValidationResult _result;

    public OperationValidator()
    {
        _result = new ValidationResult();
    }
    
    private void ValidateType(string type)
    {
        if (string.IsNullOrEmpty(type))
        {
            _result.AddError("Тип не может быть пустым.");
        }

        if (type != "доход" && type != "расход")
        {
            _result.AddError("Тип может быть только: доход/расход.");
        }
    }

    private void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            _result.AddError("Сумма операции должна быть положительной.");
        }
    }

    private void ValidateDate(DateTime date)
    {
        if (date > DateTime.Now)
        {
            _result.AddError("Дата операции не может быть в будущем.");
        }
    }
    
    private void ValidateAccount(BankAccount bankAccount)
    {
        if (bankAccount == null)
            _result.AddError("Счет не может быть null");
    }

    private void ValidateCategory(Category category)
    {
        if (category == null)
            _result.AddError("Категория не может быть null");
    }

    private void ValidateCategoryType(string operationType, Category category)
    {
        if (category.Type != operationType)
            _result.AddError($"Тип операции '{operationType}' не соответствует типу категории '{category.Type}'");
    }

    public ValidationResult Validate(Operation operation, BankAccount bankAccount, Category category)
    {
        _result = new ValidationResult();
        ValidateAccount(bankAccount);
        ValidateCategory(category);
        ValidateCategoryType(operation.Type, category);
        
        return _result;
    }

    public ValidationResult Validate(Operation operation)
    {
        _result = new ValidationResult();
        ValidateAmount(operation.Amount);
        ValidateType(operation.Type);
        ValidateDate(operation.Date);
        return _result;
    }
}