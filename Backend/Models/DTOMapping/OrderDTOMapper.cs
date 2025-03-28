using DTO;

namespace Backend.Models.DTOMapping;

public class OrderDTOMapper : IDTOMapper<Order, OrderDTO>
{
    public OrderDTO ConvertTo(Order order)
    {
        return new OrderDTO
        {
            OrderId = order.OrderId,
            TotalPrice = order.TotalPrice,
            DiscountApplied = order.DiscountApplied,
            Tax = order.Tax,
            ServiceCharge = order.ServiceCharge,
            Status = (DTO.OrderStatus) order.Status,
            CreatedAt = order.CreatedAt,
            CustomerName = order.CustomerName,
            CustomerTable = order.CustomerTable,
            OrderDetails = order.OrderDetails.Select(od => new OrderDetailDTO
            {
                Quantity = od.Quantity,
                Price = od.Price,
                ProductId = od.ProductId,
                Product = new ProductDTOMapper().ConvertTo(od.Product)
            }).ToList()
        };
    }

    public Order ConvertFrom(OrderDTO orderDto)
    {
        return new Order
        {
            OrderId = orderDto.OrderId,
            TotalPrice = orderDto.TotalPrice ?? 0,
            DiscountApplied = orderDto.DiscountApplied ?? 0,
            Tax = orderDto.Tax ?? 0,
            ServiceCharge = orderDto.ServiceCharge ?? 0,
            Status = orderDto.Status.HasValue ? (OrderStatus)orderDto.Status : OrderStatus.Pending,
            CreatedAt = orderDto.CreatedAt ?? DateTime.UtcNow,
            CustomerName = orderDto.CustomerName,
            CustomerTable = orderDto.CustomerTable,
            OrderDetails = orderDto.OrderDetails?.Select((od, index) => new OrderDetail
            {
                No = index + 1,
                Quantity = od.Quantity,
                Price = od.Price,
                ProductId = od.ProductId
            }).ToList()?? []
        };
    }

    public void CopyTo(Order source, OrderDTO target)
    {
        target.OrderId = source.OrderId;
        target.TotalPrice = source.TotalPrice;
        target.DiscountApplied = source.DiscountApplied;
        target.Tax = source.Tax;
        target.ServiceCharge = source.ServiceCharge;
        target.Status = (DTO.OrderStatus?)source.Status;
        target.CreatedAt = source.CreatedAt;
        target.CustomerName = source.CustomerName;
        target.CustomerTable = source.CustomerTable;
        target.OrderDetails = source.OrderDetails.Select(od => new OrderDetailDTO
        {
            Quantity = od.Quantity,
            Price = od.Price,
            ProductId = od.ProductId,
            Product = new ProductDTOMapper().ConvertTo(od.Product)
        }).ToList();
    }

    public void CopyFrom(Order source, OrderDTO target)
    {
        source.OrderId = target.OrderId;
        if (target.TotalPrice != null)
            source.TotalPrice = target.TotalPrice.Value;
        if (target.DiscountApplied != null)
            source.DiscountApplied = target.DiscountApplied.Value;
        if (target.Tax != null)
            source.Tax = target.Tax.Value;
        if (target.ServiceCharge != null)
            source.ServiceCharge = target.ServiceCharge.Value;
        if (target.Status != null)
            source.Status = (OrderStatus)target.Status;
        if (target.CreatedAt != null)
            source.CreatedAt = target.CreatedAt.Value;
        if (target.CustomerName != null)
            source.CustomerName = target.CustomerName;
        if (target.CustomerTable != null)
            source.CustomerTable = target.CustomerTable;
        if (target.OrderDetails != null)
        {
            // Regenerate OrderDetails with sequential 'No' for the composite key  
            source.OrderDetails = target.OrderDetails.Select((od, index) => new OrderDetail
            {
                OrderId = source.OrderId,
                No = index + 1,
                Quantity = od.Quantity,
                Price = od.Price,
                ProductId = od.ProductId
            }).ToList();
        }
    }
}
