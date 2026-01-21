namespace kpo_hw2.FacadeForValidation;

public interface IValidator<T> where T : Entity {
    public ValidationResult Validate(T entity);
}