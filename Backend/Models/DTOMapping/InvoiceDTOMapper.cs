using DTO;

namespace Backend.Models.DTOMapping;

public class InvoiceDTOMapper : IDTOMapper<Invoice, InvoiceDTO>
{
    public Invoice ConvertFrom(InvoiceDTO obj)
    {
        var expenseAmount = obj.InvoiceDetail?.Sum(detail => detail.ExpenseAmount) ?? 0f;
        return new Invoice()
        {
            InvoiceId = obj.InvoiceId,
            Name = obj.Name ?? "",
            ExpenseAmount = expenseAmount,
            InvoiceDescription = obj.InvoiceDescription,
            Timestamp = obj.Timestamp ?? DateTime.UtcNow,
            InvoiceDetail = obj.InvoiceDetail?.Select((detail, idx) => new InvoiceDetail
            {
                InvoiceId = obj.InvoiceId,
                No = idx + 1,
                Name = detail.Name,
                Tax = detail.Tax ?? 0,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId ?? null,
                Quantity = detail.Quantity
            }).ToList() ?? []
        };
    }

    public InvoiceDTO ConvertTo(Invoice obj)
    {
        return new InvoiceDTO()
        {
            InvoiceId = obj.InvoiceId,
            Name = obj.Name,
            ExpenseAmount = obj.ExpenseAmount,
            InvoiceDescription = obj.InvoiceDescription,
            Timestamp = obj.Timestamp,
            InvoiceDetail = obj.InvoiceDetail.Select(detail => new InvoiceDetailDTO
            {
                No = detail.No,
                Name = detail.Name,
                Tax = detail.Tax,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId ?? null,
                Ingredient = detail.Ingredient != null ?
                    new IngredientDTOMapper().ConvertTo(detail.Ingredient) : null,
                Quantity = detail.Quantity
            }).ToList()
        };
    }

    public void CopyFrom(Invoice from, InvoiceDTO to)
    {
        from.InvoiceId = to.InvoiceId;
        if ( to.Name != null)
            from.Name = to.Name;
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
                Tax = detail.Tax ?? 0,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId,
                Quantity = detail.Quantity
            }).ToList();
            var expenseAmount = to.InvoiceDetail.Sum(detail => detail.ExpenseAmount * detail.Quantity * (1 + detail.Tax));
            from.ExpenseAmount = expenseAmount ?? 0f;
        }
    }

    public void CopyTo(Invoice from, InvoiceDTO to)
    {
        to.InvoiceId = from.InvoiceId;
        to.ExpenseAmount = from.ExpenseAmount;
        to.InvoiceDescription = from.InvoiceDescription;
        to.Timestamp = from.Timestamp;
        to.Name = from.Name;
        if (to.InvoiceDetail != null)
        {
            to.InvoiceDetail = from.InvoiceDetail.Select(detail => new InvoiceDetailDTO()
            {
                No = detail.No,
                Name = detail.Name,
                ExpenseAmount = detail.ExpenseAmount,
                IngredientId = detail.IngredientId,
                Tax = detail.Tax,
                Ingredient = detail.Ingredient != null ?
                    new IngredientDTOMapper().ConvertTo(detail.Ingredient) : null,
                Quantity = detail.Quantity
            }).ToList();
        }
    }
}