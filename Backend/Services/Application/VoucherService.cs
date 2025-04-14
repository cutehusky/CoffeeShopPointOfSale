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

    public async Task<List<VoucherDTO>> GetAll(int offset, int limit)
    {
        if (offset < 0)
            offset = 0;
        if (limit <= 0)
            return await AppDbContext.Vouchers
                .OrderByDescending((voucher => voucher.UpdatedAt))
                .AsNoTracking()
                .Select(voucher =>
                new VoucherDTOMapper().ConvertTo(voucher)).ToListAsync();
        return await AppDbContext.Vouchers
            .OrderByDescending(voucher => voucher.UpdatedAt)
            .AsNoTracking()
            .Select(voucher =>
            new VoucherDTOMapper().ConvertTo(voucher))
            .Skip(offset)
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

    public Task<int> Count()
    {
        return AppDbContext.Vouchers.CountAsync();
    }
}