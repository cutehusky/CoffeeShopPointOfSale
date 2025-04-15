namespace DTO;

public enum VoucherStatusFilter
{
    All = 0,
    Active = 1,
    NotAvailable = 2,
    NotStarted = 2,
    Expired = 3,
}

public class VoucherDTO
{
    public Guid VoucherId { get; set; } = Guid.NewGuid();
    public string? Code { get; set; }
    public float? DiscountAmount { get; set; }
    public float? DiscountPercent { get; set; }
    public bool? IsUnlimited { get; set; }
    public int? MaxUseCount { get; set; }
    public int? UsedCount { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
}
