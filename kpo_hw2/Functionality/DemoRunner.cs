using Microsoft.Extensions.DependencyInjection;
using kpo_hw2.Analithics;
using kpo_hw2.Commands;
using kpo_hw2.Commands.DomainReposytory;
using kpo_hw2.Factory;
using kpo_hw2.FacadeForValidation;
using kpo_hw2.WorkingWithFiles.ImportFromFiles;
using kpo_hw2.WorkingWithFiles.ExportToFile;

namespace kpo_hw2;

public static class DemoRunner
{
    public static void Run(ServiceProvider provider)
    {
        IDomainModel domain = provider.GetRequiredService<IDomainModel>();

        Console.WriteLine("Демонстрация разработанной доменной модели:\n");

        DemonstrateBankAccounts(domain, provider);
        DemonstrateCategories(domain, provider);
        DemonstrateOperations(domain, provider);
        DemonstrateAnalytics(domain, provider);
        DemonstrateImportExport(domain, provider);
        DemonstrateServiceFunctions(domain, provider);

        Console.WriteLine("\nДемонстрация завершена.");
    }
    
    static void DemonstrateAllFunctionality(ServiceProvider provider)
    {
        IDomainModel domain = provider.GetRequiredService<IDomainModel>();

        Console.WriteLine("\n1. Работа со счетами:");
        DemonstrateBankAccounts(domain, provider);

        Console.WriteLine("\n2. Работа с категориями:");
        DemonstrateCategories(domain, provider);

        Console.WriteLine("\n3. Работа с операциями::");
        DemonstrateOperations(domain, provider);

        Console.WriteLine("\n4. Работа с аналитикой::");
        DemonstrateAnalytics(domain, provider);

        Console.WriteLine("\n5. Импорт и экспорт данных:");
        DemonstrateImportExport(domain, provider);

        Console.WriteLine("\n6. Сервисные функции:");
        DemonstrateServiceFunctions(domain, provider);
    }

    static void DemonstrateBankAccounts(IDomainModel domain, ServiceProvider provider)
    {
        BankAccountFactory factory = provider.GetRequiredService<BankAccountFactory>();

        Console.WriteLine("Создание счетов через команды:");
        CreateBankAccCommand cmd1 = new CreateBankAccCommand(domain, factory, 1, "Основной счет", 1000m);
        cmd1.Execute();

        CreateBankAccCommand cmd2 = new CreateBankAccCommand(domain, factory, 2, "Резервный счет", 500m);
        cmd2.Execute();
        Console.WriteLine();

        Console.WriteLine("Частичное редактирование счета:");
        EditBankAccComand editNameCmd = new EditBankAccComand(domain, 1, newName: "Основной счет (премиум)");
        editNameCmd.Execute();

        EditBankAccComand editBalanceCmd = new EditBankAccComand(domain, 1, newBalance: 1500m);
        editBalanceCmd.Execute();
        Console.WriteLine();

        Console.WriteLine("Текущие счета:");
        foreach (BankAccount account in domain.GetAllAccounts())
        {
            Console.WriteLine($"- {account.Name}: {account.Balance} руб.");
        }
        Console.WriteLine();

        Console.WriteLine("Удаление счета через команду:");
        DeleteBankAccCommand deleteCmd = new DeleteBankAccCommand(domain, 2);
        deleteCmd.Execute();
        Console.WriteLine();

        Console.WriteLine("Отмена удаления:");
        deleteCmd.Undo();
        Console.WriteLine();

        Console.WriteLine("Тест валидации ошибок:");
        try
        {
            BankAccount invalidAccount = factory.Create(-1, "", -100m);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Валидация сработала: {ex.Message}");
            Console.WriteLine();
        }
    }

    static void DemonstrateCategories(IDomainModel domain, ServiceProvider provider)
    {
        CategoryFactory factory = provider.GetRequiredService<CategoryFactory>();

        Console.WriteLine("Создание категорий через команды:");
        CreateCategoryCommand cmd1 = new CreateCategoryCommand(domain, factory, 1, "доход", "Зарплата");
        cmd1.Execute();

        CreateCategoryCommand cmd2 = new CreateCategoryCommand(domain, factory, 2, "расход", "Еда");
        cmd2.Execute();

        CreateCategoryCommand cmd3 = new CreateCategoryCommand(domain, factory, 3, "расход", "Транспорт");
        cmd3.Execute();

        CreateCategoryCommand cmd4 = new CreateCategoryCommand(domain, factory, 4, "доход", "Кэшбэк");
        cmd4.Execute();
        Console.WriteLine();

        Console.WriteLine("Частичное редактирование категории:");
        EditCategoryCommand editCategoryCmd = new EditCategoryCommand(domain, 2, newName: "Продукты питания");
        editCategoryCmd.Execute();
        Console.WriteLine();

        Console.WriteLine("Текущие категории:");
        foreach (Category category in domain.GetAllCategories())
        {
            Console.WriteLine($"- {category.Name} ({category.Type})");
        }
        Console.WriteLine();

        Console.WriteLine("Удаление категории через команду:");
        DeleteCategoryCommand deleteCmd = new DeleteCategoryCommand(domain, 4);
        deleteCmd.Execute();
        Console.WriteLine();
    }

    static void DemonstrateOperations(IDomainModel domain, ServiceProvider provider)
    {
        OperationFactory factory = provider.GetRequiredService<OperationFactory>();

        SetupDemoData(domain, provider);

        Console.WriteLine("Создание операций через команды:");

        CreateOperationCommand cmd1 = new CreateOperationCommand(domain, factory, 1, "доход", 
            domain.GetAccount(1)!, 50000, DateTime.Now, domain.GetCategory(1)!, "Зарплата за октябрь");
        cmd1.Execute();

        CreateOperationCommand cmd2 = new CreateOperationCommand(domain, factory, 2, "расход", 
            domain.GetAccount(1)!, 1500, DateTime.Now, domain.GetCategory(2)!, "Обед в кафе");
        cmd2.Execute();

        CreateOperationCommand cmd3 = new CreateOperationCommand(domain, factory, 3, "расход", 
            domain.GetAccount(1)!, 500, DateTime.Now.AddDays(-1), domain.GetCategory(3)!, "Такси");
        cmd3.Execute();

        CreateOperationCommand cmd4 = new CreateOperationCommand(domain, factory, 4, "доход", 
            domain.GetAccount(1)!, 45000, DateTime.Now.AddMonths(-1), domain.GetCategory(1)!, "Зарплата за сентябрь");
        cmd4.Execute();

        CreateOperationCommand cmd5 = new CreateOperationCommand(domain, factory, 5, "расход", 
            domain.GetAccount(1)!, 2000, DateTime.Now.AddMonths(-1), domain.GetCategory(2)!, "Продукты");
        cmd5.Execute();
        Console.WriteLine();

        Console.WriteLine("Частичное редактирование операции:");
        EditOperationCommand editOpCmd = new EditOperationCommand(domain, factory, 1, newAmount: 55000, newDescription: "Зарплата с премией");
        editOpCmd.Execute();
        Console.WriteLine();

        BankAccount? account = domain.GetAccount(1);
        Console.WriteLine($"Баланс основного счета: {account?.Balance} руб.");
        Console.WriteLine();

        Console.WriteLine("Удаление операции через команду:");
        DeleteOperationCommand deleteOpCmd = new DeleteOperationCommand(domain, 3);
        deleteOpCmd.Execute();
    }

    static void DemonstrateAnalytics(IDomainModel domain, ServiceProvider provider)
    {
        AnalithicsFacade analytics = provider.GetRequiredService<AnalithicsFacade>();

        List<Operation> operations = domain.GetAllOperations().ToList();
        List<Category> categories = domain.GetAllCategories().ToList();
    
        Console.WriteLine("Разница доходов и расходов:");
        DateTime startDate = DateTime.Now.AddMonths(-1);
        DateTime endDate = DateTime.Now;
        analytics.ShowCalculateDiff(operations, startDate, endDate);
        Console.WriteLine();

        Console.WriteLine("Группировка доходов по категориям:");
        analytics.ShowIncomesByCategory(operations, categories);
        Console.WriteLine();

        Console.WriteLine("Группировка расходов по категориям:");
        analytics.ShowExpensesByCategory(operations, categories);
        Console.WriteLine();

        analytics.ShowGetMonthlyStats(operations);
        Console.WriteLine();
    }

    static void DemonstrateImportExport(IDomainModel domain, ServiceProvider provider)
    {
        FacadeForExport exporter = provider.GetRequiredService<FacadeForExport>();
        
        List<Entity> entities = new List<Entity>();
        
        foreach (BankAccount account in domain.GetAllAccounts())
        {
            entities.Add(account);
        }
        
        foreach (Category category in domain.GetAllCategories())
        {
            entities.Add(category);
        }
        
        foreach (Operation operation in domain.GetAllOperations())
        {
            entities.Add(operation);
        }

        Console.WriteLine("Экспорт данных:");
        try
        {
            exporter.ExportToJson(entities, "export.json");
            Console.WriteLine($"JSON экспорт завершен./n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка JSON экспорта: {ex.Message}/n");
        }

        try
        {
            exporter.ExportToCsv(entities, "export.csv");
            Console.WriteLine($"CSV экспорт завершен./n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка CSV экспорта: {ex.Message}/n");
        }

        try
        {
            exporter.ExportToYaml(entities, "export.yaml");
            Console.WriteLine($"YAML экспорт завершен./n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка YAML экспорта: {ex.Message}/n");
        }

        Console.WriteLine("Импорт данных:");

        Console.WriteLine("JSON импорт:");
        try
        {
            ImportFromJson jsonImporter = new ImportFromJson();
            List<Entity> jsonEntities = jsonImporter.Import("export.json");
            ShowImportDetails("JSON", jsonEntities);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка JSON импорта: {ex.Message}/n");
        }

        Console.WriteLine("CSV импорт:");
        try
        {
            ImportFromCsv csvImporter = new ImportFromCsv();
            List<Entity> csvEntities = csvImporter.Import("export.csv");
            ShowImportDetails("CSV", csvEntities);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка CSV импорта: {ex.Message}/n");
        }

        Console.WriteLine("YAML импорт:");
        try
        {
            ImportFromYaml yamlImporter = new ImportFromYaml();
            List<Entity> yamlEntities = yamlImporter.Import("export.yaml");
            ShowImportDetails("YAML", yamlEntities);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка YAML импорта: {ex.Message}/n");
        }

        Console.WriteLine("Сравнение исходных и импортированных данных:");
        ShowComparison(entities, domain);
    }

    static void ShowImportDetails(string format, List<Entity> importedEntities)
    {
        if (importedEntities == null || !importedEntities.Any())
        {
            Console.WriteLine($"{format}: Нет импортированных данных");
            return;
        }

        List<BankAccount> accounts = importedEntities.OfType<BankAccount>().ToList();
        List<Category> categories = importedEntities.OfType<Category>().ToList();
        List<Operation> operations = importedEntities.OfType<Operation>().ToList();

        Console.WriteLine($"{format} импорт: {importedEntities.Count} сущностей");
        Console.WriteLine($"- Счетов: {accounts.Count}");
        Console.WriteLine($"- Категорий: {categories.Count}");
        Console.WriteLine($"- Операций: {operations.Count}");
        Console.WriteLine();

        if (accounts.Any())
        {
            Console.WriteLine("Примеры счетов:");
            foreach (BankAccount account in accounts.Take(2))
            {
                Console.WriteLine($"{account.Name}: {account.Balance} руб.");
            }
            Console.WriteLine();
        }

        if (categories.Any())
        {
            Console.WriteLine("Примеры категорий:");
            foreach (Category category in categories.Take(2))
            {
                Console.WriteLine($"{category.Name} ({category.Type})");
            }
            Console.WriteLine();
        }

        if (operations.Any())
        {
            Console.WriteLine("Примеры операций:");
            foreach (Operation operation in operations.Take(2))
            {
                string type = operation.Type;
                Console.WriteLine($"{type} {operation.Description}: {operation.Amount} руб.");
            }
            Console.WriteLine();
        }
    }

    static void ShowComparison(List<Entity> originalEntities, IDomainModel originalDomain)
    {
        int originalAccounts = originalEntities.OfType<BankAccount>().Count();
        int originalCategories = originalEntities.OfType<Category>().Count();
        int originalOperations = originalEntities.OfType<Operation>().Count();

        Console.WriteLine($"Исходные данные: {originalEntities.Count} сущностей");
        Console.WriteLine($"- Счетов: {originalAccounts}");
        Console.WriteLine($"- Категорий: {originalCategories}");
        Console.WriteLine($"- Операций: {originalOperations}");
        Console.WriteLine();

        string[] files = { "export.json", "export.csv", "export.yaml" };
        
        foreach (string file in files)
        {
            if (File.Exists(file))
            {
                FileInfo info = new FileInfo(file);
                Console.WriteLine($"{file}: {info.Length} байт");
            }
            else
            {
                Console.WriteLine($"{file}: файл не найден");
            }
        }
        Console.WriteLine();

        Console.WriteLine("Балансы счетов:");
        foreach (BankAccount account in originalDomain.GetAllAccounts())
        {
            Console.WriteLine($"- {account.Name}: {account.Balance} руб.");
        }
    }

    static void DemonstrateServiceFunctions(IDomainModel domain, ServiceProvider provider)
    {
        Console.WriteLine("Пересчет баланса через команду:");
        RecalculateBalanceCommand recalcCmd = new RecalculateBalanceCommand(domain, 1);
        recalcCmd.Execute();
        Console.WriteLine();

        Console.WriteLine("Измерение времени операций через декоратор:");
        CreateBankAccCommand testCommand = new CreateBankAccCommand(domain,
            provider.GetRequiredService<BankAccountFactory>(), 99, "Тестовый счет", 100m);
        TimedCommandDecorator timedCommand = new TimedCommandDecorator(testCommand);
        timedCommand.Execute();
    }

    static void SetupDemoData(IDomainModel domain, ServiceProvider provider)
    {
        if (!domain.GetAllAccounts().Any())
        {
            BankAccountFactory bankAccountFactory = provider.GetRequiredService<BankAccountFactory>();
            CategoryFactory categoryFactory = provider.GetRequiredService<CategoryFactory>();

            domain.AddAccount(bankAccountFactory.Create(1, "Основной счет", 1000m));
            domain.AddAccount(bankAccountFactory.Create(2, "Резервный счет", 500m));

            domain.AddCategory(categoryFactory.Create(1, "доход", "Зарплата"));
            domain.AddCategory(categoryFactory.Create(2, "расход", "Еда"));
            domain.AddCategory(categoryFactory.Create(3, "расход", "Транспорт"));
        }
    }
}