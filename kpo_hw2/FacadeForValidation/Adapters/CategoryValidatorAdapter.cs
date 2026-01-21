namespace kpo_hw2.FacadeForValidation;

public class CategoryValidatorAdapter : IValidator<Category>
{
    private readonly ValidationFacade _facade;

    public CategoryValidatorAdapter(ValidationFacade facade)
    {
        _facade = facade;
    }
    
    public ValidationResult Validate(Category category)
    {
        return _facade.ValidateCategory(category);
    }
}