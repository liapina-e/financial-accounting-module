namespace kpo_hw2.Analithics;

public class AnalithicsService
{
    public decimal CalculateDiff(List<Operation> operations, DateTime startDate, DateTime endDate)
    {
        decimal incomes = operations
            .Where(op => (op.Date >= startDate && op.Date <= endDate && op.Type == "доход"))
            .Sum(op => op.Amount);
        decimal expenses = operations
            .Where(op => (op.Date >= startDate && op.Date <= endDate && op.Type == "расход"))
            .Sum(op => op.Amount);
        return incomes - expenses;
    }

    public Dictionary<string, decimal> GroupIncomesByCategories(List<Operation> operations, List<Category> categories)
    {
        Dictionary<int, Category> dict = categories.ToDictionary(c => c.Id, c => c);
        return operations
            .Where(op => op.Type == "доход")
            .GroupBy(op => dict[op.CategoryId].Name)
            .ToDictionary(g => g.Key, g => g.Sum(op => op.Amount));
    }

    public Dictionary<string, decimal> GroupExpensesByCategories(List<Operation> operations, List<Category> categories)
    {
        Dictionary<int, Category> dict = categories.ToDictionary(c => c.Id, c => c);
        return operations
            .Where(op => op.Type == "расход")
            .GroupBy(op => dict[op.CategoryId].Name)
            .ToDictionary(g => g.Key, g => g.Sum(op => op.Amount));
    }
    
    /// <summary>
    /// Добавлен метод вне заданного тз для подсчета статистики по месяцам.
    /// </summary>
    /// <param name="operations"></param>
    /// <returns></returns>
    public Dictionary<string, (decimal income, decimal expense)> GetMonthlyStats(List<Operation> operations)
    {
        return operations
            .GroupBy(op => op.Date.ToString("yyyy-MM"))
            .ToDictionary(g => g.Key, g => (
                    income: g.Where(op => op.Type == "доход").Sum(op => op.Amount),
                    expense: g.Where(op => op.Type == "расход").Sum(op => op.Amount)));
    }
}