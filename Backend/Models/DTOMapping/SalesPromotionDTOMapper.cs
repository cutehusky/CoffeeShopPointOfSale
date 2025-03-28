using DTO;

namespace Backend.Models.DTOMapping;

public class SalesPromotionDTOMapper: IDTOMapper<SalesPromotion, SalesPromotionDTO>
{
    public SalesPromotionDTO ConvertTo(SalesPromotion promotion)
    {
        return new SalesPromotionDTO
        {
            PromoId = promotion.PromoId,
            Name = promotion.Name,
            PromotionType = (DTO.PromotionType) promotion.PromotionType,
            DiscountAmount = promotion.DiscountAmount,
            MinOrderAmount = promotion.MinOrderAmount,
            ValidUntil = promotion.ValidUntil,
            ProductRequired = promotion.ProductRequired.Select(p => 
                new Tuple<Guid, int>(p.ProductId, p.Quantity)).ToList(),
            ProductRequiredInstance = promotion.ProductRequired.Select(p=> 
                new Tuple<ProductDTO, int>(new ProductDTOMapper().ConvertTo(p.Product), p.Quantity)).ToList()
        };
    }

    public SalesPromotion ConvertFrom(SalesPromotionDTO dto)
    {
        switch (dto.PromotionType)
        {
            case DTO.PromotionType.Product:
                dto.MinOrderAmount = 0;
                break;
            default:
                dto.ProductRequired = null;
                break;
        }

        return new SalesPromotion
        {
            PromoId = dto.PromoId,
            Name = dto.Name ?? string.Empty,
            PromotionType = dto.PromotionType.HasValue ? (PromotionType) (dto.PromotionType): PromotionType.MinCount,
            DiscountAmount = dto.DiscountAmount ?? 0,
            MinOrderAmount = dto.MinOrderAmount ?? 0,
            ValidUntil = dto.ValidUntil ?? DateTime.MaxValue,
            ProductRequired = dto.ProductRequired?.Select(p => new SalesPromotion_Product
            {
                PromoId = dto.PromoId,
                ProductId = p.Item1,
                Quantity = p.Item2
            }).ToList() ?? []
        };
    }

    public void CopyTo(SalesPromotion from, SalesPromotionDTO to)
    {
        to.Name = from.Name;
        to.PromotionType = (DTO.PromotionType) from.PromotionType;
        to.DiscountAmount = from.DiscountAmount;
        to.MinOrderAmount = from.MinOrderAmount;
        to.ValidUntil = from.ValidUntil;
        to.ProductRequired = from.ProductRequired.Select(p => 
                        new Tuple<Guid, int>(p.ProductId, p.Quantity)).ToList();
        to.ProductRequiredInstance = from.ProductRequired.Select(p =>
            new Tuple<ProductDTO, int>(new ProductDTOMapper().ConvertTo(p.Product), p.Quantity)).ToList();
    }

    public void CopyFrom(SalesPromotion from, SalesPromotionDTO to)
    {
        from.PromoId = to.PromoId;
        if (to.Name != null)
            from.Name = to.Name;
        if (to.PromotionType != null)
            from.PromotionType = (PromotionType) to.PromotionType;
        if (to.DiscountAmount != null)
            from.DiscountAmount = (float)to.DiscountAmount;
        if (to.MinOrderAmount != null)
            from.MinOrderAmount = (float)to.MinOrderAmount;
        if (to.ValidUntil != null)
            from.ValidUntil = (DateTime)to.ValidUntil;

        if (to.ProductRequired != null)
        {
            from.ProductRequired = to.ProductRequired.Select(p => 
                new SalesPromotion_Product
                {
                    PromoId = from.PromoId,
                    ProductId = p.Item1,
                    Quantity = p.Item2
                }).ToList();
        }

        switch (from.PromotionType)
        {
            case PromotionType.Product:
                from.MinOrderAmount = 0;
                break;
            case PromotionType.MinCount:
                from.ProductRequired = new List<SalesPromotion_Product>();
                break;
        }
    }
}