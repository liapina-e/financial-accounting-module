namespace kpo_hw2.Factory;

public interface IFactory<T>
{
    T Create(params object[] parametrs);
}