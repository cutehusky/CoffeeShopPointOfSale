using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public enum PromotionType
{
    MinCount,
    Product
}

public class SalesPromotion: ITimestampedEntity
{
    [Key]
    public Guid PromoId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public PromotionType PromotionType { get; set; } = PromotionType.MinCount;
    public float DiscountAmount { get; set; }
    public float DiscountPercent { get; set; }
    public float MinOrderAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ValidUntil { get; set; }
    public ICollection<SalesPromotion_Product> ProductRequired { get; set; } = new List<SalesPromotion_Product>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[PrimaryKey(nameof(PromoId), nameof(ProductId))]
public class SalesPromotion_Product
{
    public Guid PromoId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public Product? Product { get; set; }
}