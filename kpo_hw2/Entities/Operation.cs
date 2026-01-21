using kpo_hw2.WorkingWithFiles.ExportToFile;

namespace kpo_hw2;

public class Operation : Entity
{
    public string Type { get; private set; }
    public int BankAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime Date { get; private set; }
    public string Description { get; private set; }
    public int CategoryId { get;  private set; }

    public Operation(int id, string type, BankAccount bankAccount, decimal amount, DateTime date,
        Category category, string description = null)
    {
        Id = id;
        Type = type;
        BankAccountId = bankAccount.Id;
        Amount = amount;
        Date = date;
        CategoryId = category.Id;
        Description = description ?? string.Empty;
    }

    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}