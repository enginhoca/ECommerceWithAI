using AutoMapper;
using Entities;
using Shared.DTOs.Order;

namespace Business.Mappings;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<OrderItem, OrderItemDto>()
            .ConstructUsing(src => new OrderItemDto(
                src.Id,
                src.ProductId,
                src.Product != null ? src.Product.Name : string.Empty,
                src.Quantity,
                src.UnitPrice,
                src.Quantity * src.UnitPrice));

        CreateMap<Order, OrderResponse>()
            .ConstructUsing(src => new OrderResponse(
                src.Id,
                src.AppUserId,
                src.TotalAmount,
                src.OrderDate,
                src.Status,
                src.OrderItems.Select(oi => new OrderItemDto(
                    oi.Id,
                    oi.ProductId,
                    oi.Product != null ? oi.Product.Name : string.Empty,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.Quantity * oi.UnitPrice)).ToList(),
                src.CreatedDate,
                src.IsDeleted));

        CreateMap<Order, OrderListItemDto>();
    }
}
