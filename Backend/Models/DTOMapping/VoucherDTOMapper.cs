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
            IsSingleUse = voucher.IsSingleUse,
            StartDate = voucher.StartDate,
            ExpirationDate = voucher.ExpirationDate
        };
    }

    public Voucher ConvertFrom(VoucherDTO voucher)
    {
        return new Voucher()
        {
            VoucherId = voucher.VoucherId,
            Code = voucher.Code ?? "",
            DiscountAmount = voucher.DiscountAmount ?? 0,
            IsSingleUse = voucher.IsSingleUse ?? false,
            StartDate = voucher.StartDate ?? DateTime.Today.ToUniversalTime(),
            ExpirationDate = voucher.ExpirationDate ?? DateTime.MaxValue
        };
    }

    public void CopyTo(Voucher from, VoucherDTO to)
    {
        to.VoucherId = from.VoucherId;
        to.Code = from.Code;
        to.DiscountAmount = from.DiscountAmount;
        to.IsSingleUse = from.IsSingleUse;
        to.ExpirationDate = from.ExpirationDate;
        to.StartDate = from.StartDate;
    }

    public void CopyFrom(Voucher from, VoucherDTO to)
    {
        from.VoucherId = to.VoucherId;
        if (to.Code != null)
            from.Code = to.Code;
        if (to.DiscountAmount != null)
            from.DiscountAmount = (float)to.DiscountAmount;
        if (to.IsSingleUse != null)
            from.IsSingleUse = (bool)to.IsSingleUse;
        if (to.ExpirationDate != null)
            from.ExpirationDate = (DateTime)to.ExpirationDate;
        if (to.StartDate != null)
            from.StartDate = (DateTime)to.StartDate;
    }
}