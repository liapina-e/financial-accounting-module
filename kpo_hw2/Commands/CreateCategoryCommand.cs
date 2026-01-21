using kpo_hw2.Commands.DomainReposytory;
using kpo_hw2.FacadeForValidation;
using kpo_hw2.Factory;

namespace kpo_hw2.Commands;

public class CreateCategoryCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly IFactory<Category> _factory;
    private readonly int _id;
    private readonly string _type;
    private readonly string _name;
    private Category? _createdCategory;

    public CreateCategoryCommand(IDomainModel domain, IFactory<Category> factory, int id, string type, string name)
    {
        _domain = domain;
        _factory = factory;
        _id = id;
        _type = type;
        _name = name;
    }
    
    public void Execute()
    {
        if (_domain.GetCategory(_id) != null)
        {
            Console.WriteLine("Категория с таким ID уже существует.");
            return;
        }
        
        try
        {
            _createdCategory = _factory.Create(_id, _type, _name);
            _domain.AddCategory(_createdCategory);
            Console.WriteLine($"Категория {_name} создана.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка создания категории: {ex.Message}");
        }
    }
    
    public void Undo()
    {
        if (_createdCategory != null)
        {
            _domain.RemoveCategory(_createdCategory.Id);
            Console.WriteLine($"Создание категории {_name} отменено.");
        }
    }
}