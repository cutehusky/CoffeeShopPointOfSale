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
    /// <summary>
    /// Readonly compute in backend
    /// </summary>
    public float? TotalPrice { get; set; }
    /// <summary>
    /// Readonly compute in backend
    /// </summary>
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
    
    /// <summary>
    /// Used to set
    /// </summary>
    public Guid ProductId { get; set; }
    
    public ProductDTO? Product { get; set; }
}