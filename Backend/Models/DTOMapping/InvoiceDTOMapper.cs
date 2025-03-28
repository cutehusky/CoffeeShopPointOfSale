using DTO;

namespace Backend.Models.DTOMapping;

public class InvoiceDTOMapper : IDTOMapper<Invoice, InvoiceDTO>
{
    public Invoice ConvertFrom(InvoiceDTO obj)
    {
        return new Invoice()
        {
            InvoiceId = obj.InvoiceId,
            ExpenseAmount = obj.ExpenseAmount ?? 0f,
            InvoiceDescription = obj.InvoiceDescription,
            Timestamp = obj.Timestamp ?? DateTime.UtcNow,
            InvoiceDetail = obj.InvoiceDetail?.Select((detail, idx) => new InvoiceDetail
            {
                InvoiceId = obj.InvoiceId,
                No = idx + 1,
                Name = detail.Name,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId,
                Quantity = detail.Quantity
            }).ToList() ?? []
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
            InvoiceDetail = obj.InvoiceDetail.Select(detail => new InvoiceDetailDTO
            {
                No = detail.No,
                Name = detail.Name,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId,
                Ingredient = detail.Ingredient != null ?
                    new IngredientDTOMapper().ConvertTo(detail.Ingredient) : null,
                Quantity = detail.Quantity
            }).ToList()
        };
    }

    public void CopyFrom(Invoice from, InvoiceDTO to)
    {
        from.InvoiceId = to.InvoiceId;
        if (to.ExpenseAmount != null)
            from.ExpenseAmount = (float)to.ExpenseAmount;
        if (to.InvoiceDescription != null)
            from.InvoiceDescription = to.InvoiceDescription;
        if (to.Timestamp != null)
            from.Timestamp = (DateTime)to.Timestamp;
        if (to.InvoiceDetail != null)
        {
            from.InvoiceDetail = to.InvoiceDetail.Select((detail, idx) => new InvoiceDetail
            {
                InvoiceId = to.InvoiceId,
                No = idx + 1,
                Name = detail.Name,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId ?? Guid.NewGuid(),
                Quantity = detail.Quantity
            }).ToList();
        }
    }

    public void CopyTo(Invoice from, InvoiceDTO to)
    {
        to.InvoiceId = from.InvoiceId;
        to.ExpenseAmount = from.ExpenseAmount;
        to.InvoiceDescription = from.InvoiceDescription;
        to.Timestamp = from.Timestamp;
        if (to.InvoiceDetail != null)
        {
            to.InvoiceDetail = from.InvoiceDetail.Select(detail => new InvoiceDetailDTO()
            {
                No = detail.No,
                Name = detail.Name,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId,
                Ingredient = detail.Ingredient != null ?
                    new IngredientDTOMapper().ConvertTo(detail.Ingredient) : null,
                Quantity = detail.Quantity
            }).ToList();
        }
    }
}