namespace kpo_hw2.FacadeForValidation;

public class CategoryValidator : IValidator<Category>
{
    ValidationResult _result;

    public CategoryValidator()
    {
        _result = new ValidationResult();
    }
    
    private void ValidateName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            _result.AddError("Имя не может быть пустым.");
        }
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

    public ValidationResult Validate(Category category)
    {
       _result = new ValidationResult();
       ValidateName(category.Name);
       ValidateType(category.Type);
       return _result;
    }
}