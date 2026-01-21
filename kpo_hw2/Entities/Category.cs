using kpo_hw2.WorkingWithFiles.ExportToFile;

namespace kpo_hw2;

public class Category : Entity
{
    public string Type { get; private set; }
    public string Name { get; private set; }

    public Category(int id, string type, string name)
    {
        Id = id;
        Type = type;
        Name = name;
    }

    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}