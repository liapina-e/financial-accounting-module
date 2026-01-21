using kpo_hw2.WorkingWithFiles.ExportToFile;

namespace kpo_hw2;

public abstract class Entity
{
    public int Id { get; set; }

    public abstract void Accept(IVisitor visitor);
}