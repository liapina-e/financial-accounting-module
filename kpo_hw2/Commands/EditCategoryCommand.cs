using kpo_hw2.Commands.DomainReposytory;
using kpo_hw2.FacadeForValidation;

namespace kpo_hw2.Commands;

public class EditCategoryCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly int _id;
    private readonly string? _newType;
    private readonly string? _newName;
    private Category? _oldCategory;
    private Category? _newCategory;

    public EditCategoryCommand(IDomainModel domain, int id, string? newType = null, string? newName = null)
    {
        _domain = domain;
        _id = id;
        _newType = newType;
        _newName = newName;
    }
    
    public void Execute()
    {
        _oldCategory = _domain.GetCategory(_id);
        if (_oldCategory == null)
        {
            Console.WriteLine("Категория не найдена.");
            return;
        }

        string updatedType = _newType ?? _oldCategory.Type;
        string updatedName = _newName ?? _oldCategory.Name;
        
        _newCategory = new Category(_id, updatedType, updatedName);
        _domain.EditCategory(_newCategory);

        if (_oldCategory == _newCategory)
        {
            Console.WriteLine($"Категория с ID {_id} не изменена (нет изменений).");
            return;
        }
            
        Console.WriteLine($"Категория с ID {_id} изменена.");
    }
    
    public void Undo()
    {
        if (_oldCategory != null && _newCategory != null)
        {
            _domain.EditCategory(_oldCategory);
            Console.WriteLine($"Изменения категории {_newCategory.Name} отменены.");
        }
    }
}