namespace kpo_hw2.Analithics;

public class AnalithicsFacade
{
    AnalithicsService _service = new();

    public void ShowCalculateDiff(List<Operation> operations, DateTime startDate, DateTime endDate)
    {
        decimal diff = _service.CalculateDiff(operations, startDate, endDate);
        Console.WriteLine($"Разница м/у доходами и расходами за период времени с {startDate.ToString()} по {endDate.ToString()}: {diff}");
    }

    public void ShowIncomesByCategory(List<Operation> operations, List<Category> categories)
    {
        Console.WriteLine("Доходы по категориям:");

        Dictionary<string, decimal> dict = _service.GroupIncomesByCategories(operations, categories);
        if (!dict.Any())
        {
            Console.WriteLine("Нет данных о доходах");
            return;
        }
        
        foreach (KeyValuePair<string, decimal> item in dict)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
        
        Console.WriteLine($"Всего доходов: {dict.Values.Sum()}");
    }

    public void ShowExpensesByCategory(List<Operation> operations, List<Category> categories)
    {
        Console.WriteLine("Расходы по категориям:");
        
        Dictionary<string, decimal> dict = _service.GroupExpensesByCategories(operations, categories);
        if (!dict.Any())
        {
            Console.WriteLine("Нет данных о расходах");
            return;
        }
        
        foreach (KeyValuePair<string, decimal> item in dict)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
        
        Console.WriteLine($"Всего расходов: {dict.Values.Sum()}");
    }

    public void ShowGetMonthlyStats(List<Operation> operations)
    {
        Console.WriteLine("Статистика по месяцам:");

        Dictionary<string, (decimal income, decimal expense)> dict = _service.GetMonthlyStats(operations);
        
        if (!dict.Any())
        {
            Console.WriteLine("Нет данных для анализа");
            return;
        }
        
        foreach (KeyValuePair<string, (decimal income, decimal expense)> item in dict.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{item.Key}: Доходы {item.Value.income}, Расходы {item.Value.expense}");
        }
    }
}