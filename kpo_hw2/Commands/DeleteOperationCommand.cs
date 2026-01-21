using kpo_hw2.Commands.DomainReposytory;

namespace kpo_hw2.Commands;

public class DeleteOperationCommand : ICommand
{
    private readonly IDomainModel _domain;
    private readonly int _id;
    private Operation? _operation;

    public DeleteOperationCommand(IDomainModel domain, int id)
    {
        _domain = domain;
        _id = id;
    }
    
    public void Execute()
    {
        _operation = _domain.GetOperation(_id);
        if (_operation == null)
        {
            Console.WriteLine("Операция не найдена.");
            return;
        }
        
        _domain.RemoveOperation(_id);
        Console.WriteLine($"Операция с ID {_id} удалена.");
    }
    
    public void Undo()
    {
        if (_operation != null)
        {
            _domain.AddOperation(_operation);
            Console.WriteLine("Удаление операции отменено.");
        }
    }
}