namespace kpo_hw2.WorkingWithFiles.ExportToFile;

public interface IVisitor
{
    public void Visit(BankAccount bankAccount);
    public void Visit(Category category);
    public void Visit(Operation operation);
    public string WriteToFile();
}