using kpo_hw2.FacadeForValidation;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace kpo_hw2.WorkingWithFiles.ExportToFile;

public class YamlExportVisitor : IVisitor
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
        
        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitNull)
            .Build();

        return serializer.Serialize(res);
    }
}