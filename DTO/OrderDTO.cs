namespace DTO;


public enum OrderStatusFilter
{
    All = 0,
    Pending,
    Processing,
    Completed,
    Canceled
}

public enum OrderStatus
{
    Pending,
    Processing, 
    Completed, 
    Canceled
}

// TODO: don't allow to update after create the OrderDetails, AppliedVouchers, Tax, ServiceCharge, CreatedAt
public class OrderDTO
{
    public Guid OrderId { get; set; } = Guid.NewGuid();
    
    /// <summary>
    /// Readonly (used in reporting) in client, compute in backend
    /// </summary>
    public float? TotalPrice { get; set; }
    
    /// <summary>
    /// Get from backend to show the discount in UI
    /// and used to send to backend to verify the discount
    /// </summary>
    public float? DiscountApplied { get; set; }

    /// <summary>
    /// Send to backend to calculate the discount when create only (not update)
    /// </summary>
    public Guid? AppliedVoucherId { get; set; } = Guid.Empty;
    
    /// <summary>
    /// Used to get
    /// </summary>
    public VoucherDTO? AppliedVoucher { get; set; }
    
    public float? Tax { get; set; } = 0.1f;
    public float? ServiceCharge { get; set; } = 0.05f;
    public OrderStatus? Status { get; set; }
    /// <summary>
    /// Readonly in client
    /// </summary>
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
    public Guid? ProductId { get; set; }
    
    public ProductDTO? Product { get; set; }
}