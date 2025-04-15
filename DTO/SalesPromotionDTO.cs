namespace DTO;

public enum PromotionStatusFilter
{
    All = 0,
    Active = 1,
    NotStarted = 2,
    Expired = 3,
}

public enum PromotionType
{
    MinCount,
    Product
}

public class SalesPromotionDTO
{
    public Guid PromoId { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public PromotionType? PromotionType { get; set; }
    public float? DiscountAmount { get; set; }
    public float? DiscountPercent { get; set; }
    public float? MinOrderAmount { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? ValidUntil { get; set; }
    /// <summary>
    /// Used to set list of item
    /// key: product id, value: count
    /// </summary>
    public ICollection<Tuple<Guid, int>>? ProductRequired { get; set; }
    
    /// <summary>
    /// Used to get product object list
    /// Key: Product object, value: count
    /// </summary>
    public ICollection<Tuple<ProductDTO, int>>? ProductRequiredInstance { get; set; }
}