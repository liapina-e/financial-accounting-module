namespace kpo_hw2.FacadeForValidation;

public class ValidationResult
{
    public List<string> Errors { get; set; } = new List<string>();
    public bool IsValid => !Errors.Any();

    public override string ToString()
    {
        return string.Join(Environment.NewLine, Errors);
    }

    public void AddError(string error)
    {
        Errors.Add(error);
    }
}   