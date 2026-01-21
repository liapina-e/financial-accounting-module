using System.Text.Json;
using System.Text.Json.Serialization;

namespace kpo_hw2.WorkingWithFiles.ExportToFile;

public class JsonExportVisitor : IVisitor
{
    private readonly List<object> _bankAccounts = new List<object>();
    private readonly List<object> _categories = new List<object>();
    private readonly List<object> _operations = new List<object>();
    
    public void Visit(BankAccount bankAccount)
    {
        _bankAccounts.Add(new { id = bankAccount.Id, name = bankAccount.Name, balance = bankAccount.Balance });
    }

    public void Visit(Category category)
    {
        _categories.Add(new { id = category.Id, type = category.Type, name = category.Name });
    }

    public void Visit(Operation operation)
    {
        _operations.Add(new
        {
            id = operation.Id,
            type = operation.Type,
            bankAccountId = operation.BankAccountId,
            amount = operation.Amount,
            date = operation.Date.ToString("yyyy-MM-dd"),
            categoryId = operation.CategoryId,
            description = operation.Description ?? null
        });
    }

    public string WriteToFile()
    {
        var res = new
        {
            bankAccounts = _bankAccounts,
            categories = _categories,
            operations = _operations
        };

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        return JsonSerializer.Serialize(res, options);
    }
}