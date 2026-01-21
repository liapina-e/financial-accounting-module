using kpo_hw2.WorkingWithFiles.ExportToFile;

namespace kpo_hw2;

public class BankAccount : Entity
{
    public string Name { get; private set; }
    public decimal Balance { get; internal set; }

    public BankAccount(int id, string name, decimal balance)
    {
        Id = id;
        Name = name;
        Balance = balance;
    }

    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}