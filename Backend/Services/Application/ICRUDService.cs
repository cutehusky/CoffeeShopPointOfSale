namespace Backend.Services.Application;

public interface ICRUDService<T>
{
    public Task<bool> Add(T value);
    public Task<List<T>> GetAll(int offset, int limit, int filter);
    public Task<T?> GetById(Guid id);
    public Task<bool> Update(T newValue);
    public Task<bool> DeleteById(Guid id);
    public Task<int> Count(int filter);
}