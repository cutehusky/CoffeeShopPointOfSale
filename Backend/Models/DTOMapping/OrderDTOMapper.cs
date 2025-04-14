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
                ProductId = od.ProductId,
                Product = new ProductDTOMapper().ConvertTo(od.Product)
            }).ToList()
        };
    }

    public Order ConvertFrom(OrderDTO orderDto)
    {
        var totalPrice = orderDto.OrderDetails?.Sum(od => od.Price * od.Quantity) ?? 0;
        var discount = orderDto.DiscountApplied ?? 0;
        totalPrice -= orderDto.DiscountApplied ?? 0;
        totalPrice *= (1 + (orderDto.Tax ?? 0f) + (orderDto.ServiceCharge ?? 0f));
        return new Order
        {
            OrderId = orderDto.OrderId,
            TotalPrice = totalPrice,
            DiscountApplied = discount,
            Tax = orderDto.Tax ?? 0.1f,
            AppliedVoucherId = (orderDto.AppliedVoucherId == null || orderDto.AppliedVoucherId == Guid.Empty) ? null : orderDto.AppliedVoucherId,
            ServiceCharge = orderDto.ServiceCharge ?? 0.05f,
            Status = orderDto.Status.HasValue ? (OrderStatus)orderDto.Status : OrderStatus.Pending,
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
        target.AppliedVoucherId = source.AppliedVoucherId ?? null;
        target.AppliedVoucher = source.AppliedVoucher != null ? new VoucherDTOMapper().ConvertTo(source.AppliedVoucher) : null;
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
        var totalPrice = source.OrderDetails.Sum(od => od.Price * od.Quantity);
        // TODO: calculate discount based on applied voucher and promotion
        var discount = source.DiscountApplied;
        totalPrice -= source.DiscountApplied;
        totalPrice *= (1 + source.Tax + source.ServiceCharge);
        source.TotalPrice = totalPrice;
        source.DiscountApplied = discount;
    }
}
