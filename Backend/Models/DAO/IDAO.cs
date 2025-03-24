namespace Backend.Models.DAO;

public interface IDAO<T>
{
    List<T> GetAll(int offset, int limit);
    T? GetById(string id);
    void Update(T newValue);
    void DeleteById(string id);
}