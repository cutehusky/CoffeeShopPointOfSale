using DTO;

namespace Backend.Models.DTOMapping;

public class VoucherDTOMapper: IDTOMapper<Voucher, VoucherDTO>
{
    public VoucherDTO ConvertTo(Voucher voucher)
    {
        return new VoucherDTO()
        {
            VoucherId = voucher.VoucherId,
            Code = voucher.Code,
            DiscountAmount = voucher.DiscountAmount,
            DiscountPercent = voucher.DiscountPercent,
            MaxUseCount = voucher.MaxUseCount,
            UsedCount = voucher.UsedCount,
            StartDate = voucher.StartDate,
            ExpirationDate = voucher.ExpirationDate,
            IsUnlimited = voucher.IsUnlimited
        };
    }

    public Voucher ConvertFrom(VoucherDTO voucher)
    {
        if (voucher.IsUnlimited ?? true)
        {
            voucher.MaxUseCount = 0;
        }
        else
        {
            voucher.MaxUseCount = (voucher.MaxUseCount ?? 0) < (voucher.UsedCount ?? 0)
                ? voucher.UsedCount
                : voucher.MaxUseCount;
        }
        
        voucher.StartDate ??= DateTime.Today.ToUniversalTime();
        voucher.ExpirationDate ??= DateTime.MaxValue;
        if (voucher.StartDate > voucher.ExpirationDate)
        {
            voucher.ExpirationDate = voucher.StartDate?.AddDays(1);
        }
        
        return new Voucher()
        {
            VoucherId = voucher.VoucherId,
            Code = voucher.Code ?? "",
            DiscountAmount = voucher.DiscountAmount ?? 0,
            DiscountPercent = voucher.DiscountPercent ?? 0,
            MaxUseCount = voucher.MaxUseCount ?? 0,
            UsedCount = voucher.UsedCount ?? 0,
            StartDate = voucher.StartDate ?? DateTime.Today.ToUniversalTime(),
            ExpirationDate = voucher.ExpirationDate ?? DateTime.MaxValue,
            IsUnlimited = voucher.IsUnlimited ?? true
        };
    }

    public void CopyTo(Voucher from, VoucherDTO to)
    {
        to.VoucherId = from.VoucherId;
        to.Code = from.Code;
        to.DiscountAmount = from.DiscountAmount;
        to.DiscountPercent = from.DiscountPercent;
        to.MaxUseCount = from.MaxUseCount;
        to.UsedCount = from.UsedCount;
        to.ExpirationDate = from.ExpirationDate;
        to.StartDate = from.StartDate;
        to.IsUnlimited = from.IsUnlimited;
    }

    public void CopyFrom(Voucher from, VoucherDTO to)
    {
        from.VoucherId = to.VoucherId;
        if (to.Code != null)
            from.Code = to.Code;
        if (to.DiscountAmount != null)
            from.DiscountAmount = (float)to.DiscountAmount;
        if (to.DiscountPercent != null)
            from.DiscountPercent = (float)to.DiscountPercent;
        if (to.MaxUseCount != null)
            from.MaxUseCount = (int)to.MaxUseCount;
        if (to.UsedCount != null)
            from.UsedCount = (int)to.UsedCount;
        if (to.ExpirationDate != null)
            from.ExpirationDate = (DateTime)to.ExpirationDate;
        if (to.StartDate != null)
            from.StartDate = (DateTime)to.StartDate;
        if (to.IsUnlimited != null)
            from.IsUnlimited = (bool)to.IsUnlimited;
        
        if (from.StartDate > from.ExpirationDate)
        {
            from.ExpirationDate = from.StartDate.AddDays(1); 
        }
        
        if (from.IsUnlimited)
        {
            from.MaxUseCount = 0;
        }
        else
        {
            from.MaxUseCount = from.MaxUseCount < from.UsedCount
                ? from.UsedCount
                : from.MaxUseCount;
        }

    }
}