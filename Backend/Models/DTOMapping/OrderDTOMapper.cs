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
            AppliedVoucherId = order.AppliedVoucherId ?? null,
            AppliedVoucher = order.AppliedVoucher != null ? new VoucherDTOMapper().ConvertTo(order.AppliedVoucher) : null,
            OrderDetails = order.OrderDetails.Select(od => new OrderDetailDTO
            {
                Quantity = od.Quantity,
                Price = od.Price,
                ProductId = od.ProductId ?? Guid.Empty,
                Product = od.Product != null ? new ProductDTOMapper().ConvertTo(od.Product) : null
            }).ToList()
        };
    }

    /// <summary>
    /// For Add pending order
    /// </summary>
    /// <param name="orderDto"></param>
    /// <returns></returns>
    public Order ConvertFrom(OrderDTO orderDto)
    {
        return new Order
        {
            OrderId = orderDto.OrderId,
            Tax = orderDto.Tax ?? 0.1f,
            ServiceCharge = orderDto.ServiceCharge ?? 0.05f,
            Status = OrderStatus.Pending,
            CustomerName = orderDto.CustomerName,
            CustomerTable = orderDto.CustomerTable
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
        target.AppliedVoucherId = source.AppliedVoucherId ?? null;
        target.AppliedVoucher = source.AppliedVoucher != null ? new VoucherDTOMapper().ConvertTo(source.AppliedVoucher) : null;
        target.CreatedAt = source.CreatedAt;
        target.CustomerName = source.CustomerName;
        target.CustomerTable = source.CustomerTable;
        target.OrderDetails = source.OrderDetails.Select(od => new OrderDetailDTO
        {
            Quantity = od.Quantity,
            Price = od.Price,
            ProductId = od.ProductId ?? null,
            Product = od.Product != null ? new ProductDTOMapper().ConvertTo(od.Product) : null
        }).ToList();
    }

    public void CopyFrom(Order source, OrderDTO target)
    {
        source.OrderId = target.OrderId;
        if (target.Tax != null)
            source.Tax = target.Tax.Value;
        if (target.ServiceCharge != null)
            source.ServiceCharge = target.ServiceCharge.Value;
        if (target.Status != null)
            source.Status = (OrderStatus)target.Status;
        if (target.CustomerName != null)
            source.CustomerName = target.CustomerName;
        if (target.CustomerTable != null)
            source.CustomerTable = target.CustomerTable;
        if (target.AppliedVoucherId != null) {
            source.AppliedVoucherId = target.AppliedVoucherId == Guid.Empty ? null : target.AppliedVoucherId;
            source.AppliedVoucher = null;
        } 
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

        if (target.OrderDetails != null || target.AppliedVoucher != null)
        {
            var totalPrice = source.OrderDetails.Sum(od => od.Price * od.Quantity);
            var discount = target.DiscountApplied ?? 0;
            totalPrice -= source.DiscountApplied;
            totalPrice *= (1 + source.Tax + source.ServiceCharge);
            source.TotalPrice = totalPrice;
            source.DiscountApplied = discount;
        }
    }
}
