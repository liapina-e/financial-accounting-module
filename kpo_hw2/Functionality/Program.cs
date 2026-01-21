using Microsoft.Extensions.DependencyInjection;
using kpo_hw2.Analithics;
using kpo_hw2.Commands;
using kpo_hw2.Commands.DomainReposytory;
using kpo_hw2.Factory;
using kpo_hw2.FacadeForValidation;
using kpo_hw2.WorkingWithFiles.ImportFromFiles;
using kpo_hw2.WorkingWithFiles.ExportToFile;

namespace kpo_hw2;

class Program
{
    static void Main(string[] args)
    {
        ServiceCollection services = new ServiceCollection();

        services.AddSingleton<DomainRepository>();
        services.AddSingleton<IDomainModel>(provider =>
        {
            DomainRepository repository = provider.GetRequiredService<DomainRepository>();
            return new DomainRepositoryProxy(repository);
        });


        services.AddSingleton<IValidator<BankAccount>, BankAccountValidator>();
        services.AddSingleton<IValidator<Category>, CategoryValidator>();
        services.AddSingleton<IValidator<Operation>, OperationValidator>();

        services.AddSingleton<BankAccountFactory>();
        services.AddSingleton<CategoryFactory>();
        services.AddSingleton<OperationFactory>();

        services.AddSingleton<ValidationFacade>();
        services.AddSingleton<AnalithicsFacade>();
        services.AddSingleton<AnalithicsService>();
        services.AddSingleton<FacadeForExport>();

        services.AddTransient<CreateBankAccCommand>();
        services.AddTransient<EditBankAccComand>();
        services.AddTransient<DeleteBankAccCommand>();

        services.AddTransient<CreateCategoryCommand>();
        services.AddTransient<EditCategoryCommand>();
        services.AddTransient<DeleteCategoryCommand>();

        services.AddTransient<CreateOperationCommand>();
        services.AddTransient<EditOperationCommand>();
        services.AddTransient<DeleteOperationCommand>();

        services.AddTransient<RecalculateBalanceCommand>();
        
        ServiceProvider provider = services.BuildServiceProvider();

        DemoRunner.Run(provider);
    }
} 

