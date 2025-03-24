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
            ExpirationDate = voucher.ExpirationDate
        };
    }

    public Voucher ConvertFrom(VoucherDTO voucher)
    {
        return new Voucher()
        {
            VoucherId = voucher.VoucherId,
            Code = voucher.Code,
            DiscountAmount = voucher.DiscountAmount,
            IsSingleUse = voucher.IsSingleUse,
            ExpirationDate = voucher.ExpirationDate
        };
    }

    public void CopyTo(Voucher from, VoucherDTO to)
    {
        to.VoucherId = from.VoucherId;
        to.VoucherId = from.VoucherId;
        to.Code = from.Code;
        to.DiscountAmount = from.DiscountAmount;
        to.IsSingleUse = from.IsSingleUse;
        to.ExpirationDate = from.ExpirationDate;
    }

    public void CopyFrom(Voucher from, VoucherDTO to)
    {
        from.VoucherId = to.VoucherId;
        from.VoucherId = to.VoucherId;
        from.Code = to.Code;
        from.DiscountAmount = to.DiscountAmount;
        from.IsSingleUse = to.IsSingleUse;
        from.ExpirationDate = to.ExpirationDate;
    }
}