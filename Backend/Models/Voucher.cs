using System.ComponentModel.DataAnnotations;

namespace Backend.Models;


public class Voucher: ITimestampedEntity
{
    [Key]
    public Guid VoucherId { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = "";
    public float DiscountAmount { get; set; }
    public bool IsSingleUse { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
