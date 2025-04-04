namespace DTO;

public class ActionResponse<T>
{
    public T Result { get; set; }
}

public class GetAllResponse<T>
{
    public List<T> Result { get; set; }
    public int Total { get; set; }
}