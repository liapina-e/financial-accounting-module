using YamlDotNet.Serialization;

namespace kpo_hw2.WorkingWithFiles.ImportFromFiles;

public class ImportFromYaml : Importer
{
    protected override List<string> ReadFromFile(string path)
    {
        List<string> lines = new List<string>() {File.ReadAllText(path)};
        return lines;
    }

    protected override List<Entity> ParseFromFile(List<string> content)
    {
        if (content == null || content.Count == 0)
        {
            throw new ArgumentException("YAML файл пустой.");
        }

        string yamlContent = content[0];
        List<Entity> entities = new List<Entity>();

        try
        {
            IDeserializer deserializer = new DeserializerBuilder().Build();
            dynamic data = deserializer.Deserialize<dynamic>(yamlContent);

            if (data.ContainsKey("bankAccounts"))
            {
                foreach (dynamic accountData in data["bankAccounts"])
                {
                    try
                    {
                        ValidateBankAccountYaml(accountData);
                        
                        BankAccount account = new BankAccount(Convert.ToInt32(accountData["id"]), (string)accountData["name"],
                            Convert.ToDecimal(accountData["balance"]));
                        entities.Add(account);
                    }
                    catch (Exception ex)
                    {
                        throw new FormatException($"Ошибка парсинга банковского счета: {ex.Message}");
                    }
                }
            }

            if (data.ContainsKey("categories"))
            {
                foreach (dynamic categoryData in data["categories"])
                {
                    try
                    {
                        ValidateCategoryYaml(categoryData);
                        
                        Category category = new Category( Convert.ToInt32(categoryData["id"]), (string)categoryData["type"],
                            (string)categoryData["name"]);
                        entities.Add(category);
                    }
                    catch (Exception ex)
                    {
                        throw new FormatException($"Ошибка парсинга категории: {ex.Message}");
                    }
                }
            }

            if (data.ContainsKey("operations"))
            {
                Dictionary<int, BankAccount> accountsDict = entities.OfType<BankAccount>().ToDictionary(a => a.Id, a => a);
                Dictionary<int, Category> categoriesDict = entities.OfType<Category>().ToDictionary(c => c.Id, c => c);

                foreach (dynamic operationData in data["operations"])
                {
                    try
                    {
                        ValidateOperationYaml(operationData);
                        
                        int bankAccountId = Convert.ToInt32(operationData["bankAccountId"]);
                        int categoryId = Convert.ToInt32(operationData["categoryId"]);

                        if (!accountsDict.ContainsKey(bankAccountId))
                        {
                            throw new FormatException($"Счет с ID {bankAccountId} не найден");
                        }

                        if (!categoriesDict.ContainsKey(categoryId))
                        {
                            throw new FormatException($"Категория с ID {categoryId} не найдена");
                        }

                        DateTime operationDate;
                        if (operationData["date"] is DateTime dateTime)
                        {
                            operationDate = dateTime;
                        }
                        else
                        {
                            operationDate = DateTime.Parse((string)operationData["date"]);
                        }

                        string description = null;
                        if (operationData.ContainsKey("description") && operationData["description"] != null)
                        {
                            description = (string)operationData["description"];
                        }

                        Operation operation = new Operation(Convert.ToInt32(operationData["id"]), (string)operationData["type"], accountsDict[bankAccountId],
                            Convert.ToDecimal(operationData["amount"]), operationDate, categoriesDict[categoryId], description);
                        entities.Add(operation);
                    }
                    catch (Exception ex)
                    {
                        throw new FormatException($"Ошибка парсинга операции: {ex.Message}");
                    }
                }
            }

            if (entities.Count == 0)
            {
                throw new FormatException("YAML файл не содержит данных для импорта");
            }
        }
        catch (YamlDotNet.Core.YamlException ex)
        {
            throw new FormatException($"Ошибка синтаксиса YAML: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new FormatException($"Ошибка обработки YAML: {ex.Message}");
        }

        return entities;
    }
    
    private void ValidateBankAccountYaml(dynamic accountData)
    {
        if (!accountData.ContainsKey("id"))
        {
            throw new FormatException("Отсутствует поле 'id'");
        }

        if (!accountData.ContainsKey("name"))
        {
            throw new FormatException("Отсутствует поле 'name'");
        }

        if (!accountData.ContainsKey("balance"))
        {
            throw new FormatException("Отсутствует поле 'balance'");
        }
    }

    private void ValidateCategoryYaml(dynamic categoryData)
    {
        if (!categoryData.ContainsKey("id"))
        {
            throw new FormatException("Отсутствует поле 'id'");
        }

        if (!categoryData.ContainsKey("type"))
        {
            throw new FormatException("Отсутствует поле 'type'");
        }

        if (!categoryData.ContainsKey("name"))
        {
            throw new FormatException("Отсутствует поле 'name'");
        }
    }

    private void ValidateOperationYaml(dynamic operationData)
    {
        string[] requiredFields = { "id", "type", "bankAccountId", "amount", "date", "categoryId" };
        
        foreach (string field in requiredFields)
        {
            if (!operationData.ContainsKey(field))
            {
                throw new FormatException($"Отсутствует обязательное поле '{field}'");
            }
        }

        try
        {
            if (!(operationData["date"] is DateTime))
            {
                DateTime.Parse((string)operationData["date"]);
            }
        }
        catch
        {
            throw new FormatException("Некорректный формат даты");
        }
    }
}