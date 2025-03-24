namespace DTO;

public enum PromotionType
{
    MinCount,
    Product
}

public class SalesPromotionDTO
{
    public Guid PromoId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public PromotionType PromotionType { get; set; } = PromotionType.MinCount;
    public float DiscountAmount { get; set; }
    public float MinOrderAmount { get; set; }
    public DateTime ValidUntil { get; set; }
    /// <summary>
    /// key: product id, value: count
    /// </summary>
    public ICollection<Tuple<Guid, int>>? ProductRequired { get; set; }
}