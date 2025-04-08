using DTO;

namespace CoffeeShopPointOfSale.Services.Interfaces;

public interface IProductService: IRepository<ProductDTO>, IFileStorage
{
    
}