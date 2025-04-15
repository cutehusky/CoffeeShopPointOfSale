namespace Backend.Services;

public interface IRepository<T>
{
    Task<bool> Add(T value);
    Task<List<T>> GetAll(int offset, int limit, int filter);
    Task<T?> GetById(Guid id);
    Task<bool> Update(T newValue);
    Task<bool> DeleteById(Guid id);
    Task<int> Count(int filter);
}