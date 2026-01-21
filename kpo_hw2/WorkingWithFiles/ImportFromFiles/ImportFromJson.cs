using System.Text.Json;

namespace kpo_hw2.WorkingWithFiles.ImportFromFiles;

public class ImportFromJson : Importer
{
    protected override List<string> ReadFromFile(string path)
    {
        List<string> lines = new List<string>() { File.ReadAllText(path) };
        return lines;
    }

    protected override List<Entity> ParseFromFile(List<string> content)
    {
        if (content == null || content.Count == 0)
        {
            throw new ArgumentException("JSON файл пустой.");
        }

        string jsonContent = content[0];
        var entities = new List<Entity>();

        try
        {
            using JsonDocument document = JsonDocument.Parse(jsonContent);
            JsonElement root = document.RootElement;

            if (root.TryGetProperty("bankAccounts", out JsonElement accountsElement))
            {
                foreach (JsonElement accountElement in accountsElement.EnumerateArray())
                {
                    BankAccount account = ParseBankAccount(accountElement);
                    entities.Add(account);
                }
            }

            if (root.TryGetProperty("categories", out JsonElement categoriesElement))
            {
                foreach (JsonElement categoryElement in categoriesElement.EnumerateArray())
                {
                    Category category = ParseCategory(categoryElement);
                    entities.Add(category);
                }
            }

            if (root.TryGetProperty("operations", out JsonElement operationsElement))
            {
                Dictionary<int, BankAccount> accountsDict = entities.OfType<BankAccount>().ToDictionary(a => a.Id, a => a);
                Dictionary<int, Category> categoriesDict = entities.OfType<Category>().ToDictionary(c => c.Id, c => c);

                foreach (JsonElement operationElement in operationsElement.EnumerateArray())
                {
                    Operation operation = ParseOperation(operationElement, accountsDict, categoriesDict);
                    if (operation != null)
                    {
                        entities.Add(operation);
                    }
                }
            }
        }
        catch (JsonException ex)
        {
            throw new FormatException($"Ошибка парсинга JSON: {ex.Message}");
        }

        return entities;
    }

    private BankAccount ParseBankAccount(JsonElement element)
    {
        ValidateBankAccountJson(element);

        return new BankAccount(element.GetProperty("id").GetInt32(), element.GetProperty("name").GetString(), 
            element.GetProperty("balance").GetDecimal());
    }

    private Category ParseCategory(JsonElement element)
    {
        ValidateCategoryJson(element);

        return new Category(element.GetProperty("id").GetInt32(), element.GetProperty("type").GetString(),
            element.GetProperty("name").GetString());
    }

    private Operation ParseOperation(JsonElement element, Dictionary<int, BankAccount> accounts, Dictionary<int, Category> categories)
    {
        ValidateOperationJson(element);

        int bankAccountId = element.GetProperty("bankAccountId").GetInt32();
        int categoryId = element.GetProperty("categoryId").GetInt32();

        if (!accounts.TryGetValue(bankAccountId, out BankAccount bankAccount))
        {
            throw new FormatException($"Счет с ID {bankAccountId} не найден");
        }

        if (!categories.TryGetValue(categoryId, out Category category))
        {
            throw new FormatException($"Категория с ID {categoryId} не найдена");
        }

        return new Operation(
            element.GetProperty("id").GetInt32(), element.GetProperty("type").GetString(), bankAccount,
            element.GetProperty("amount").GetDecimal(), element.GetProperty("date").GetDateTime(), category, 
            element.TryGetProperty("description", out JsonElement descriptionElement) ? descriptionElement.GetString() : null
        );
    }

    private void ValidateBankAccountJson(JsonElement element)
    {
        if (!element.TryGetProperty("id", out _) || 
            !element.TryGetProperty("name", out _) || 
            !element.TryGetProperty("balance", out _))
        {
            throw new FormatException("BankAccount JSON должен содержать поля: id, name, balance");
        }
    }

    private void ValidateCategoryJson(JsonElement element)
    {
        if (!element.TryGetProperty("id", out _) || !element.TryGetProperty("type", out _) || 
            !element.TryGetProperty("name", out _))
        {
            throw new FormatException("Category JSON должен содержать поля: id, type, name");
        }
    }

    private void ValidateOperationJson(JsonElement element)
    {
        string[] requiredFields = { "id", "type", "bankAccountId", "amount", "date", "categoryId" };
        
        foreach (string field in requiredFields)
        {
            if (!element.TryGetProperty(field, out _))
            {
                throw new FormatException($"Operation JSON должен содержать поле: {field}");
            }
        }
    }
}