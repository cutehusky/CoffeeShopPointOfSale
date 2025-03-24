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
    public float TotalPrice { get; set; } = 0;
    public float DiscountApplied { get; set; } = 0;
    public float Tax { get; set; } = 0;
    public float ServiceCharge { get; set; } = 0;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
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