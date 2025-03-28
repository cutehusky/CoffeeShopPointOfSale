using DTO;
using Backend.Models.DTOMapping;
using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Services.Application;

public class InvoiceService : EntityFrameworkService, IRepository<InvoiceDTO>
{
    public InvoiceService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<bool> Add(InvoiceDTO value)
    {
        try
        {
            var invoice = new InvoiceDTOMapper().ConvertFrom(value);
            await AppDbContext.Invoices.AddAsync(invoice);
            var rowAffected = await AppDbContext.SaveChangesAsync();
            return rowAffected != 0;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public async Task<List<InvoiceDTO>> GetAll(int offset, int limit)
    {
        if (offset < 0)
            offset = 0;
        if (limit <= 0)
            return await AppDbContext.Invoices
                .Include(invoice => invoice.InvoiceDetail)
                .ThenInclude(detail => detail.Ingredient)
                .Select(invoice =>
                new InvoiceDTOMapper().ConvertTo(invoice)).ToListAsync();
        return await AppDbContext.Invoices.AsNoTracking()
            .Include(invoice => invoice.InvoiceDetail)
            .ThenInclude(detail => detail.Ingredient)
            .Select(invoice => new InvoiceDTOMapper().ConvertTo(invoice))
            .Skip(offset)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<InvoiceDTO?> GetById(Guid id)
    {
        return await AppDbContext.Invoices
            .Where(invoice => invoice.InvoiceId == id)
            .Include(invoice => invoice.InvoiceDetail)
            .ThenInclude(detail => detail.Ingredient)
            .Select(invoice => new InvoiceDTOMapper().ConvertTo(invoice))
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<bool> Update(InvoiceDTO newValue)
    {
        var target = await AppDbContext.Invoices
        .Where(invoice => invoice.InvoiceId == newValue.InvoiceId)
        .Include(invoice => invoice.InvoiceDetail)
        .FirstOrDefaultAsync();

        if (target == null)
            return false;

        new InvoiceDTOMapper().CopyFrom(target, newValue);

        if (target.InvoiceDetail == null)
        {
            target.InvoiceDetail = new List<InvoiceDetail>();
        }
        else
        {
            target.InvoiceDetail.Clear();
        }

        if (newValue.InvoiceDetail != null)
        {
            foreach (var detail in newValue.InvoiceDetail)
            {
                target.InvoiceDetail.Add(new InvoiceDetail
                {
                    InvoiceId = target.InvoiceId,
                    No = detail.No,
                    Name = detail.Name,
                    ExpenseAmount = detail.ExpenseAmount,
                    Quantity = detail.Quantity,
                    IngredientId = detail.IngredientId
                });
            }
        }

        var rowAffected = await AppDbContext.SaveChangesAsync();
        return rowAffected != 0;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var rowAffected = await AppDbContext.Invoices
                            .Where(invoice => invoice.InvoiceId == id)
                            .ExecuteDeleteAsync();
        return rowAffected != 0;
    }
}