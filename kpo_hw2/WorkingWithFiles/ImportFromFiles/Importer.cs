using System.ComponentModel.DataAnnotations;
using System.Transactions;
using kpo_hw2.FacadeForValidation;
using ValidationResult = kpo_hw2.FacadeForValidation.ValidationResult;

namespace kpo_hw2.WorkingWithFiles.ImportFromFiles;

public abstract class Importer
{
    ValidationFacade _facade;

    public Importer()
    {
        _facade = new ValidationFacade();
    }
    
    public List<Entity> Import(string path)
    {
        try
        {
            ValidateFile(path);
            List<string> content = ReadFromFile(path);
            List<Entity> entities = ParseFromFile(content);

            ValidateData(entities);

            List<BankAccount> bankAccounts = entities.OfType<BankAccount>().ToList();
            List<Category> categories = entities.OfType<Category>().ToList();
            List<Operation> operations = entities.OfType<Operation>().ToList();

            ValidateOperation(operations, bankAccounts, categories);

            return entities;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка импорта: {e.Message}");
            throw;
        }
    }

    protected abstract List<string> ReadFromFile(string path);
    protected abstract List<Entity> ParseFromFile(List<string> content);

    protected virtual void ValidateFile(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            throw new ArgumentNullException(nameof(path));
        }
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("File not found", path);
        }
    }

    protected virtual void ValidateData(List<Entity> data)
    {
        if (data == null || data.Count == 0)
        {
            throw new ArgumentNullException(nameof(data));
        }
        
        List<string> errors = new List<string>();
        
        foreach (Entity entity in data)
        {
            if (entity == null)
            {
                errors.Add("Обнаружен объект null.");
            }
            ValidationResult res = null;
            if (entity is BankAccount account)
            { 
                res = _facade.ValidateBankAccount((BankAccount)entity);
            } 
            else if (entity is Category category)
            {
                res = _facade.ValidateCategory((Category)entity);
            }
            else
            { 
                res =  _facade.ValidateOperation((Operation)entity);
            }

            if (res == null)
            {
                errors.Add($"Неизвестный тип объекта: {entity.GetType().Name}");
                continue;
            }

            if (!res.IsValid)
            {
                errors.Add(res.ToString());
            }
        }

        if (errors.Any())
        {
            string errorMessage = "Ошибки валидации данных:\n" + string.Join("\n", errors);
            throw new ValidationException(errorMessage);
        }
        
    }

    protected virtual void ValidateOperation(List<Operation> operations, List<BankAccount> accounts,
        List<Category> categories)
    {
        if (operations == null || operations.Count == 0)
        {
            return;
        }
        
        List<string> errors = new List<string>();

        foreach (Operation operation in operations)
        {
            BankAccount bank = accounts.FirstOrDefault(a => a.Id == operation.BankAccountId);
            Category caterory = categories.FirstOrDefault(c => c.Id == operation.CategoryId);

            if (bank == null || caterory == null)
            {
                int id = operation.Id;
                errors.Add($"Для данной операции {id} не найдены соответствующие данные из классов BankAccount и Category.");
                continue;
            }
            
            ValidationResult res = _facade.ValidateOperationWithDependencies(operation, bank, caterory);
            if (!res.IsValid)
            {
                errors.Add(res.ToString());
            }
        }

        if (errors.Any())
        {
            string errorMessage = "Ошибки валидации зависимостей:\n" + string.Join("\n", errors);
            throw new ValidationException(errorMessage);
        }
    }
}