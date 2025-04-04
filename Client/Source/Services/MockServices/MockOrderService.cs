using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockOrderService: IOrderService
{
    public Task<bool> Add(OrderDTO value)
    {
        return Task.FromResult(true);
    }

    public Task<Tuple<List<OrderDTO>, int>> GetAll(int offset, int limit)
    {
        throw new NotImplementedException();
        // return an array of 10 items of OrderViewModel type
        //return Task.FromResult(new List<OrderDTO> {
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Pending,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 1",
        //        CustomerTable = "Table 1",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Processing,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 2",
        //        CustomerTable = "Table 2",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Completed,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 3",
        //        CustomerTable = "Table 3",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Canceled,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 4",
        //        CustomerTable = "Table 4",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Pending,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 5",
        //        CustomerTable = "Table 5",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Processing,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 6",
        //        CustomerTable = "Table 6",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Completed,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 7",
        //        CustomerTable = "Table 7",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Canceled,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 8",
        //        CustomerTable = "Table 8",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Pending,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 9",
        //        CustomerTable = "Table 9",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    },
        //    new OrderDTO
        //    {
        //        OrderId = Guid.NewGuid(),
        //        Status = OrderStatus.Processing,
        //        CreatedAt = DateTime.Now,
        //        TotalPrice = 0,
        //        DiscountApplied = 0,
        //        Tax = 0,
        //        ServiceCharge = 0,
        //        CustomerName = "Customer 10",
        //        CustomerTable = "Table 10",
        //        OrderDetails = new List<OrderDetailDTO>()
        //    }
        //});
    }

    public Task<OrderDTO?> GetById(Guid id)
    {
        return Task.FromResult<OrderDTO?>(new OrderDTO
        {
            OrderId = id,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.Now,
            TotalPrice = 0,
            DiscountApplied = 0,
            Tax = 0,
            ServiceCharge = 0,
            CustomerName = "Customer 1",
            CustomerTable = "Table 1",
            OrderDetails = new List<OrderDetailDTO>()
            {
                new OrderDetailDTO {
                    Quantity = 1,
                    Price = 10,
                    ProductId = Guid.NewGuid(),
                    Product = new ProductDTO
                    {
                        Name = "Product 1",
                        Price = 10,
                        Category = "Category 1",
                        Description = "Description 1",
                        ImageUrl = "https://via.placeholder.com/150"
                    }
                },
                new OrderDetailDTO {
                    Quantity = 2,
                    Price = 20,
                    ProductId = Guid.NewGuid(),
                    Product = new ProductDTO
                    {
                        Name = "Product 2",
                        Price = 20,
                        Category = "Category 2",
                        Description = "Description 2",
                        ImageUrl = "https://via.placeholder.com/150"
                    }
                },
            }
        });
    }

    public Task<bool> Update(OrderDTO newValue)
    {
        return Task.FromResult(true);
    }

    public Task<bool> DeleteById(Guid id)
    {
        return Task.FromResult(true);
    }
}