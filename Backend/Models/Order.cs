using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public enum OrderStatus
{
    Pending,
    Processing, 
    Completed, 
    Canceled
}

public class Order: ITimestampedEntity
{
    [Key]
    public Guid OrderId { get; set; } = Guid.NewGuid();
    public float TotalPrice { get; set; } = 0;
    public float DiscountApplied { get; set; } = 0;
    public float Tax { get; set; } = 0;
    public float ServiceCharge { get; set; } = 0;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerTable { get; set; }
    
    public Guid? AppliedVoucherId { get; set; }
    public Voucher? AppliedVoucher { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}

[PrimaryKey(nameof(OrderId), nameof(No))]
public class OrderDetail
{
    public Guid OrderId { get; set; }
    public Order? Order { get; set; }
    public int No { get; set; }
    public int Quantity { get; set; }
    public float Price { get; set; }
    public Guid? ProductId { get; set; }
    public Product? Product { get; set; }
}