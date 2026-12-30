using AutoMapper;
using Data.UnitOfWork;
using Entities;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.DTOs.Order;

using Business.Abstract;

namespace Business.Concrete;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponseDTO<OrderResponse>> CreateAsync(string userId, OrderCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            return ResponseDTO<OrderResponse>.Fail("Sipariş öğeleri boş olamaz.", 400);
        }

        var order = new Order { AppUserId = userId, OrderDate = DateTime.UtcNow, Status = OrderStatus.Pending, CreatedDate = DateTime.UtcNow };

        foreach (var item in request.Items)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null || product.IsDeleted)
            {
                return ResponseDTO<OrderResponse>.Fail($"Ürün bulunamadı: {item.ProductId}", 404);
            }

            if (product.Stock < item.Quantity)
            {
                return ResponseDTO<OrderResponse>.Fail($"Yetersiz stok: {product.Name}", 400);
            }

            product.Stock -= item.Quantity;
            _unitOfWork.Repository<Product>().Update(product);

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                CreatedDate = DateTime.UtcNow
            });
        }

        order.TotalAmount = order.OrderItems.Sum(i => i.Quantity * i.UnitPrice);
        await _unitOfWork.Repository<Order>().AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = _mapper.Map<OrderResponse>(order);
        return ResponseDTO<OrderResponse>.Success(response, "Sipariş oluşturuldu.", 201);
    }

    public async Task<ResponseDTO<OrderResponse>> CreateFromCartAsync(string userId, CancellationToken cancellationToken = default)
    {
        var cart = await _unitOfWork.Repository<Cart>()
            .Query()
            .Include(c => c.CartItems).ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.AppUserId == userId, cancellationToken);

        if (cart is null || cart.CartItems.Count == 0)
        {
            return ResponseDTO<OrderResponse>.Fail("Sepet boş.", 400);
        }

        var request = new OrderCreateRequest(cart.CartItems.Select(ci => new OrderItemCreateRequest(ci.ProductId, ci.Quantity)).ToList());

        var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await CreateAsync(userId, request, cancellationToken);

            if (result.IsSuccess)
            {
                foreach (var item in cart.CartItems.ToList())
                {
                    _unitOfWork.Repository<CartItem>().Remove(item);
                }
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return result;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            await transaction.DisposeAsync();
        }
    }

    public async Task<ResponseDTO<List<OrderListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Repository<Order>()
            .Query()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return ResponseDTO<List<OrderListItemDto>>.Success(_mapper.Map<List<OrderListItemDto>>(orders));
    }

    public async Task<ResponseDTO<OrderResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Repository<Order>()
            .Query()
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
        {
            return ResponseDTO<OrderResponse>.Fail("Sipariş bulunamadı.", 404);
        }

        return ResponseDTO<OrderResponse>.Success(_mapper.Map<OrderResponse>(order));
    }

    public async Task<ResponseDTO<List<OrderListItemDto>>> GetByUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Repository<Order>()
            .Query()
            .Where(o => o.AppUserId == userId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return ResponseDTO<List<OrderListItemDto>>.Success(_mapper.Map<List<OrderListItemDto>>(orders));
    }

    public async Task<ResponseDTO<OrderResponse>> UpdateStatusAsync(OrderUpdateStatusRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Repository<Order>().GetByIdAsync(request.Id, cancellationToken);
        if (order is null)
        {
            return ResponseDTO<OrderResponse>.Fail("Sipariş bulunamadı.", 404);
        }

        order.Status = request.Status;
        order.UpdatedDate = DateTime.UtcNow;
        _unitOfWork.Repository<Order>().Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResponseDTO<OrderResponse>.Success(_mapper.Map<OrderResponse>(order), "Sipariş durumu güncellendi.");
    }
}