using DTO;

namespace Backend.Models.DTOMapping;

public class InvoiceDTOMapper : IDTOMapper<Invoice, InvoiceDTO>
{
    public Invoice ConvertFrom(InvoiceDTO obj)
    {
        return new Invoice()
        {
            InvoiceId = obj.InvoiceId == Guid.Empty ? Guid.NewGuid() : obj.InvoiceId,
            ExpenseAmount = obj.ExpenseAmount ?? 0f,
            InvoiceDescription = obj.InvoiceDescription,
            Timestamp = obj.Timestamp ?? new DateTime(),
            InvoiceDetail = obj.InvoiceDetail?.Select(detail => new InvoiceDetail
            {
                InvoiceId = obj.InvoiceId,
                No = detail.No,
                Name = detail.Name,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId ?? Guid.NewGuid(),
                Quantity = detail.Quantity
            }).ToList()
        };
    }

    public InvoiceDTO ConvertTo(Invoice obj)
    {
        return new InvoiceDTO()
        {
            InvoiceId = obj.InvoiceId,
            ExpenseAmount = obj.ExpenseAmount,
            InvoiceDescription = obj.InvoiceDescription,
            Timestamp = obj.Timestamp,
            InvoiceDetail = obj.InvoiceDetail?.Select(detail => new InvoiceDetailDTO
            {
                No = detail.No,
                Name = detail.Name,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId,
                Quantity = detail.Quantity
            }).ToList()
        };
    }

    public void CopyFrom(Invoice from, InvoiceDTO to)
    {
        from.InvoiceId = to.InvoiceId;
        from.ExpenseAmount = to.ExpenseAmount ?? 0f;
        from.InvoiceDescription = to.InvoiceDescription ?? "";
        from.Timestamp = to.Timestamp ?? new DateTime();
        from.InvoiceDetail = to.InvoiceDetail?.Select(detail => new InvoiceDetail
        {
            InvoiceId = to.InvoiceId,
            No = detail.No,
            Name = detail.Name,
            ExpenseAmount = detail.ExpenseAmount,
            IngredientId = detail.IngredientId ?? Guid.NewGuid(),
            Quantity = detail.Quantity
        }).ToList();
    }

    public void CopyTo(Invoice to, InvoiceDTO from)
    {
        to.InvoiceId = from.InvoiceId;
        to.ExpenseAmount = from.ExpenseAmount ?? 0f;
        to.InvoiceDescription = from.InvoiceDescription ?? "";
        to.Timestamp = from.Timestamp ?? new DateTime();
        if (to.InvoiceDetail != null)
        {
            to.InvoiceDetail = from.InvoiceDetail?.Select(detail => new InvoiceDetail
            {
                InvoiceId = from.InvoiceId,
                No = detail.No,
                Name = detail.Name,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId ?? Guid.NewGuid(),
                Quantity = detail.Quantity
            }).ToList();
        }
    }
}