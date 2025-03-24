using System.ComponentModel.DataAnnotations;

namespace Backend.Models;


public class Voucher
{
    [Key]
    public Guid VoucherId { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = "";
    public float DiscountAmount { get; set; }
    public bool IsSingleUse { get; set; }
    public DateTime ExpirationDate { get; set; }
}
