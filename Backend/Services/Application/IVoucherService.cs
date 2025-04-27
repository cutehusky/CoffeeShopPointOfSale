using DTO;

namespace Backend.Services.Application;

public interface IVoucherService: ICRUDService<VoucherDTO>
{
    public Task<VoucherDTO?> GetByCode(string code);
}