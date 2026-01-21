using kpo_hw2.Commands.DomainReposytory;

namespace kpo_hw2.Commands;

public class DeleteCategoryCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly int _id;
    private Category? _category;

    public DeleteCategoryCommand(IDomainModel domain, int id)
    {
        _domain = domain;
        _id = id;
    }
    
    public void Execute()
    {
        _category = _domain.GetCategory(_id);
        if (_category == null)
        {
            Console.WriteLine("Категория не найдена.");
            return;
        }

        List<Operation> operations = _domain.GetAllOperations()
            .Where(op => op.CategoryId == _id)
            .ToList();
            
        if (operations.Any())
        {
            Console.WriteLine($"Нельзя удалить категорию {_category.Name}. Она используется в {operations.Count} операциях.");
            return;
        }
        
        _domain.RemoveCategory(_id);
        Console.WriteLine($"Категория {_category.Name} с ID {_id} удалена.");
    }
    
    public void Undo()
    {
        if (_category != null)
        {
            _domain.AddCategory(_category);
            Console.WriteLine($"Удаление категории {_category.Name} отменено.");
        }
    }
}