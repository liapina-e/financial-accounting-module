namespace kpo_hw2.WorkingWithFiles.ImportFromFiles;

public class ImportFromCsv : Importer
{
    protected override List<string> ReadFromFile(string path)
    {
        List<string> lines = new List<string>();
        foreach (string line in File.ReadLines(path))
        {
            lines.Add(line);
        }

        return lines;
    }
    
    protected override List<Entity> ParseFromFile(List<string> content)
    {
        if (content == null || content.Count == 0)
        {
            throw new ArgumentException("CSV файл пустой.");
        }
        
        List<Entity> entities = new List<Entity>();
        Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();
        Dictionary<int, Category> categories = new Dictionary<int, Category>();

        foreach (string line in content)
        {
            if (ShouldSkipLine(line))
            {
                continue;
            }
            
            string[] values = line.Split(';');
            string entityType = values[0].Trim().ToLower();
            
            if (entityType == "bankaccount")
            {
                ValidateBankAccountFormat(values);
                BankAccount account = CreateBankAccount(values);
                entities.Add(account);
                accounts[account.Id] = account;
            }
            else if (entityType == "category")
            {
                ValidateCategoryFormat(values);
                Category category = CreateCategory(values);
                entities.Add(category);
                categories[category.Id] = category;
            }
        }

        foreach (string line in content)
        {
            if (ShouldSkipLine(line))
            {
                continue;
            }
            
            string[] values = line.Split(';');
            string entityType = values[0].Trim().ToLower();
            
            if (entityType == "operation")
            {
                ValidateOperationFormat(values, accounts, categories);
                Operation operation = CreateOperation(values, accounts, categories);
                
                if (operation != null)
                {
                    entities.Add(operation);
                }
            }
        }
        
        return entities;
    }

    private void ValidateBankAccountFormat(string[] values)
    {
        if (values.Length < 4)
        {
            throw new FormatException("BankAccount требует 4 поля");
        }
        
        if (!int.TryParse(values[1], out _))
        {
            throw new FormatException("Некорректный ID счета");
        }
        
        if (!decimal.TryParse(values[3], out _))
        {
            throw new FormatException("Некорректный баланс");
        }
    }

    private void ValidateCategoryFormat(string[] values)
    {
        if (values.Length < 4)
        {
            throw new FormatException("Category требует 4 поля");
        }
        
        if (!int.TryParse(values[1], out _))
        {
            throw new FormatException("Некорректный ID категории");
        }
    }

    private void ValidateOperationFormat(string[] values, Dictionary<int, BankAccount> accounts, Dictionary<int, Category> categories)
    {
        if (values.Length < 7)
        {
            throw new FormatException("Operation требует 7 полей");
        }
        
        if (!int.TryParse(values[1], out _))
        {
            throw new FormatException("Некорректный ID операции");
        }
        
        if (!int.TryParse(values[2], out int accountId))
        {
            throw new FormatException("Некорректный ID счета");
        }
        
        if (!int.TryParse(values[6], out int categoryId))
        {
            throw new FormatException("Некорректный ID категории");
        }
        
        if (!int.TryParse(values[4], out _))
        {
            throw new FormatException("Некорректная сумма");
        }
        
        if (!DateTime.TryParse(values[5], out _))
        {
            throw new FormatException("Некорректная дата");
        }
        
        if (!accounts.ContainsKey(accountId))
        {
            throw new FormatException($"Счет с ID {accountId} не найден");
        }
        
        if (!categories.ContainsKey(categoryId))
        {
            throw new FormatException($"Категория с ID {categoryId} не найдена");
        }
    }

    private BankAccount CreateBankAccount(string[] values)
    {
        return new BankAccount(int.Parse(values[1]), values[2], decimal.Parse(values[3]));
    }

    private Category CreateCategory(string[] values)
    {
        return new Category(int.Parse(values[1]), values[2], values[3]);
    }

    private Operation CreateOperation(string[] values, Dictionary<int, BankAccount> accounts, Dictionary<int, Category> categories)
    {
        return new Operation(
            int.Parse(values[1]),
            values[3],
            accounts[int.Parse(values[2])],
            int.Parse(values[4]),
            DateTime.Parse(values[5]),
            categories[int.Parse(values[6])],
            values.Length > 7 ? values[7] : null
        );
    }

    private bool ShouldSkipLine(string line)
    {
        return string.IsNullOrWhiteSpace(line) || line.StartsWith("#");
    }
}