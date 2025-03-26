namespace Backend.Models.DAO.Interfaces;

public interface IDAO<T>
{
    List<T> GetAll(int offset, int limit);
    T? GetById(Guid id);
    void Update(T newValue);
    void DeleteById(Guid id);
}