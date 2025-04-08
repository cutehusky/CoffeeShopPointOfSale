using System.ComponentModel.DataAnnotations;

namespace Backend.Models;


public class Voucher: ITimestampedEntity
{
    [Key]
    public Guid VoucherId { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = "";
    public float DiscountAmount { get; set; }
    public float DiscountPercent { get; set; }
    public int MaxUseCount { get; set; }
    public int UsedCount { get; set; }
    public bool IsUnlimited { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
