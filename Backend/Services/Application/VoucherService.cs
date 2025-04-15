using Backend.Models.DTOMapping;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class VoucherService : EntityFrameworkService, IRepository<VoucherDTO>
{
    public VoucherService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<bool> Add(VoucherDTO value)
    {
        try
        {
            await AppDbContext.Vouchers.AddAsync(
                new VoucherDTOMapper().ConvertFrom(value));
            var rowAffected = await AppDbContext.SaveChangesAsync();
            return rowAffected != 0;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    public async Task<List<VoucherDTO>> GetAll(int offset, int limit, int filter)
    {
        if (offset < 0)
            offset = 0;
        var now = DateTime.Now.ToUniversalTime();
        var query = AppDbContext.Vouchers.AsNoTracking();
        var voucherStatusFilter = (VoucherStatusFilter)filter;
        query = voucherStatusFilter switch
        {
            VoucherStatusFilter.Active => query.Where(voucher => voucher.StartDate <= now
                                                                && voucher.ExpirationDate >= now
                                                                && (voucher.IsUnlimited || voucher.MaxUseCount > voucher.UsedCount)),
            VoucherStatusFilter.Expired => query.Where(voucher => voucher.ExpirationDate < now),
            VoucherStatusFilter.NotStarted => query.Where(voucher => voucher.StartDate > now),
            VoucherStatusFilter.NotAvailable => query.Where(voucher => voucher.StartDate <= now
                                                                       && voucher.ExpirationDate >= now 
                                                                       && voucher.IsUnlimited == false 
                                                                       && voucher.MaxUseCount <= voucher.UsedCount),
            _ => query
        };
        var selectQuery = query
            .OrderByDescending(voucher => voucher.UpdatedAt)
            .Select(voucher => new VoucherDTOMapper().ConvertTo(voucher));
        if (limit <= 0)
            return await selectQuery.ToListAsync();
        return await selectQuery.Skip(offset)
            .Take(limit).ToListAsync();
    }

    public async Task<VoucherDTO?> GetById(Guid id)
    {
        return await AppDbContext.Vouchers.Where(voucher => voucher.VoucherId == id).Select(voucher =>
            new VoucherDTOMapper().ConvertTo(voucher)).AsNoTracking().FirstOrDefaultAsync();
    }

    public async Task<VoucherDTO?> GetByCode(string code)
    {
        return await AppDbContext.Vouchers.Where(voucher => voucher.Code == code).Select(voucher =>
            new VoucherDTOMapper().ConvertTo(voucher)).AsNoTracking().FirstOrDefaultAsync();
    }

    public async Task<bool> Update(VoucherDTO newValue)
    {
        var target = await AppDbContext.Vouchers.Where(voucher => newValue.VoucherId == voucher.VoucherId)
            .FirstOrDefaultAsync();
        if (target == null)
        {
            return false;
        }

        new VoucherDTOMapper().CopyFrom(target, newValue);
        var rowAffect = await AppDbContext.SaveChangesAsync();
        return rowAffect != 0;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var rowAffected = await AppDbContext.Vouchers
            .Where(v => v.VoucherId == id)
            .ExecuteDeleteAsync();
        return rowAffected != 0;
    }

    public Task<int> Count(int filter)
    {
        var now = DateTime.Now.ToUniversalTime();
        var query = AppDbContext.Vouchers.AsNoTracking();
        var voucherStatusFilter = (VoucherStatusFilter)filter;
        query = voucherStatusFilter switch
        {
            VoucherStatusFilter.Active => query.Where(voucher => voucher.StartDate <= now
                                                                 && voucher.ExpirationDate >= now 
                                                                 && (voucher.IsUnlimited || voucher.MaxUseCount > voucher.UsedCount)),
            VoucherStatusFilter.NotAvailable => query.Where(voucher => voucher.StartDate <= now
                                                               && voucher.ExpirationDate >= now 
                                                               && voucher.IsUnlimited == false 
                                                               && voucher.MaxUseCount <= voucher.UsedCount),
            VoucherStatusFilter.Expired => query.Where(voucher => voucher.ExpirationDate < now),
            VoucherStatusFilter.NotStarted => query.Where(voucher => voucher.StartDate > now),
            _ => query
        };
        return query.CountAsync();
    }
}