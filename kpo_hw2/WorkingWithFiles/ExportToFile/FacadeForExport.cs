using System.Text;

namespace kpo_hw2.WorkingWithFiles.ExportToFile;

public class FacadeForExport
{
    private void ValidateInput(List<Entity> entities, string filePath)
    {
        if (entities == null || !entities.Any())
            throw new ArgumentException("Список сущностей для экспорта пуст");
            
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь к файлу не может быть пустым");
    }
    
    public void ExportToCsv(List<Entity> list, string path)
    {
        CsvExportVisitor visitor = new CsvExportVisitor();
        Export(list, path, visitor);
    }

    public void ExportToJson(List<Entity> list, string path)
    {
        JsonExportVisitor visitor = new JsonExportVisitor();
        Export(list, path, visitor);
    }

    public void ExportToYaml(List<Entity> list, string path)
    {
        YamlExportVisitor visitor = new YamlExportVisitor();
        Export(list, path, visitor);
    }

    private void Export(List<Entity> list, string path, IVisitor visitor)
    {
        ValidateInput(list, path);
        
        foreach (Entity entity in list)
        {
            entity.Accept(visitor);
        }
        
        string content = visitor.WriteToFile();
        File.WriteAllText(path, content, Encoding.UTF8);
        Console.WriteLine("Данные успешно загружены в файл.");
    }
}