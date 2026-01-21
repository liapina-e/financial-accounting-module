namespace kpo_hw2.WorkingWithFiles.ExportToFile;

public class CsvExportVisitor : IVisitor
{
    private readonly List<string> _list = new();
    public void Visit(BankAccount bankAccount)
    {
        _list.Add($"BankAccount;{bankAccount.Id};{EscapeCsv(bankAccount.Name)};{bankAccount.Balance}");
    }

    public void Visit(Category category)
    {
        _list.Add($"Category;{category.Id};{category.Type};{EscapeCsv(category.Name)}");
    }

    public void Visit(Operation operation)
    {
        if (operation.Description != null)
        {
            _list.Add($"Operation;{operation.Id};{operation.BankAccountId};{EscapeCsv(operation.Type)};{operation.Amount};{operation.Date:yyyy-MM-dd};{operation.CategoryId};{EscapeCsv(operation.Description)}");
        }
        else
        {
            _list.Add($"Operation;{operation.Id};{operation.BankAccountId};{EscapeCsv(operation.Type)};{operation.Amount};{operation.Date:yyyy-MM-dd};{operation.CategoryId}");
        }
    }

    public string WriteToFile()
    {
        return string.Join(Environment.NewLine, _list);
    }
    
    private string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (value.Contains(";") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
    
}