using kpo_hw2.FacadeForValidation;

namespace kpo_hw2.Factory;

public class CategoryFactory : IFactory<Category>
{
    private readonly IValidator<Category> _validator;

    public CategoryFactory(IValidator<Category> validator)
    {
        _validator = validator;
    }
    
    public Category Create(params object[] parametrs)
    {
        if (parametrs.Length < 3)
        {
            throw new ArgumentException("Необходимо передать: id, type, name");
        }
        int id = (int)parametrs[0];
        string type = (string)parametrs[1];
        string name = (string)parametrs[2];
        
        Category category = new Category(id, type, name);
        
        ValidationResult result = _validator.Validate(category);

        if (!result.IsValid)
        {
            throw new ArgumentException($"Ошибки валидации счета: {result.ToString()}");
        }
        
        return category;
    }
}