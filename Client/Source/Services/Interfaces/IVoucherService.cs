using DTO;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Services.Interfaces;

public interface IVoucherService : IRepository<VoucherDTO>
{
    Task<VoucherDTO?> GetByCode(string code);

}