namespace DTO;

public enum OrderStatus
{
    Pending,
    Processing, 
    Completed, 
    Canceled
}

public class OrderDTO
{
    public Guid OrderId { get; set; } = Guid.NewGuid();
    public float? TotalPrice { get; set; }
    public float? DiscountApplied { get; set; }
    public float? Tax { get; set; }
    public float? ServiceCharge { get; set; }
    public OrderStatus? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerTable { get; set; }
    public ICollection<OrderDetailDTO>? OrderDetails { get; set; }
}

public class OrderDetailDTO
{
    public int Quantity { get; set; }
    public float Price { get; set; }
    public Guid ProductId { get; set; }
}