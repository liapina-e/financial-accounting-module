using System.Diagnostics;

namespace kpo_hw2.Commands;

public class TimedCommandDecorator : ICommand
{
    private readonly ICommand _command;
    private readonly string _name;

    public TimedCommandDecorator(ICommand command, string name = null)
    {
        _command = command;
        _name = name ?? command.GetType().Name;
    }
    public void Execute()
    {
        Stopwatch sw = Stopwatch.StartNew();
        try
        {
            Console.WriteLine($"Начало выполнения сценария: {_name}");
            _command.Execute();
        }
        finally
        {
            sw.Stop();
            Console.WriteLine($"Сценарий {_name} выполнился за {sw.ElapsedMilliseconds} мс.");
        }
    }
}