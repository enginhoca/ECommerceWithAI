using AutoMapper;
using Data.UnitOfWork;
using Entities;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.DTOs.Cart;

using Business.Abstract;

namespace Business.Concrete;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CartService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private async Task<Cart> GetOrCreateCartAsync(string userId, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Repository<Cart>()
            .Query()
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.AppUserId == userId, cancellationToken);

        if (cart is null)
        {
            cart = new Cart { AppUserId = userId, CreatedDate = DateTime.UtcNow };
            await _unitOfWork.Repository<Cart>().AddAsync(cart, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return cart;
    }

    public async Task<ResponseDTO<CartResponse>> GetCartAsync(string userId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        await _unitOfWork.Repository<Cart>().Query()
            .Include(c => c.CartItems).ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.Id == cart.Id, cancellationToken);

        var items = cart.CartItems.Select(ci => new CartItemDto(
            ci.Id,
            ci.ProductId,
            ci.Product?.Name ?? string.Empty,
            ci.Quantity,
            ci.UnitPrice,
            ci.Quantity * ci.UnitPrice)).ToList();

        var response = new CartResponse(userId, items, items.Sum(i => i.TotalPrice));
        return ResponseDTO<CartResponse>.Success(response);
    }

    public async Task<ResponseDTO<CartResponse>> AddItemAsync(string userId, CartAddItemRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null || product.IsDeleted)
        {
            return ResponseDTO<CartResponse>.Fail("Ürün bulunamadı.", 404);
        }

        if (product.Stock < request.Quantity)
        {
            return ResponseDTO<CartResponse>.Fail("Yetersiz stok.", 400);
        }

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);

        var existing = cart.CartItems.FirstOrDefault(ci => ci.ProductId == request.ProductId);
        if (existing is not null)
        {
            existing.Quantity += request.Quantity;
            existing.UnitPrice = product.Price;
            _unitOfWork.Repository<CartItem>().Update(existing);
        }
        else
        {
            var item = new CartItem
            {
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = request.Quantity,
                UnitPrice = product.Price,
                CreatedDate = DateTime.UtcNow
            };
            await _unitOfWork.Repository<CartItem>().AddAsync(item, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<ResponseDTO<CartResponse>> UpdateItemAsync(string userId, CartUpdateItemRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0)
        {
            return ResponseDTO<CartResponse>.Fail("Miktar 0'dan büyük olmalıdır.", 400);
        }

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var item = cart.CartItems.FirstOrDefault(ci => ci.Id == request.CartItemId);
        if (item is null)
        {
            return ResponseDTO<CartResponse>.Fail("Sepet öğesi bulunamadı.", 404);
        }

        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.ProductId, cancellationToken);
        if (product is null || product.IsDeleted)
        {
            return ResponseDTO<CartResponse>.Fail("Ürün bulunamadı.", 404);
        }

        if (product.Stock < request.Quantity)
        {
            return ResponseDTO<CartResponse>.Fail("Yetersiz stok.", 400);
        }

        item.Quantity = request.Quantity;
        item.UnitPrice = product.Price;
        _unitOfWork.Repository<CartItem>().Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<ResponseDTO<CartResponse>> RemoveItemAsync(string userId, int cartItemId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
        if (item is null)
        {
            return ResponseDTO<CartResponse>.Fail("Sepet öğesi bulunamadı.", 404);
        }

        _unitOfWork.Repository<CartItem>().Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetCartAsync(userId, cancellationToken);
    }
}