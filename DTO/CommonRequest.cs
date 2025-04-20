namespace DTO;

public class IdRequest
{
    public string Id { get; set; }
}

public enum FilterType;

public enum TimeRange
{
    Daily,
    Weekly,
    Monthly,
    Quarterly,
    Yearly
}
