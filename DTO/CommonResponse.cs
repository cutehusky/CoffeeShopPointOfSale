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

public class ChartData<T>
{
    public string Label { get; set; } = string.Empty;
    public T Value { get; set; }
}

public class ChartDataFloat: ChartData<float>
{
}

public class ChartDataInt:  ChartData<int>
{
}