using System.Net;
using AvrangNova.Frontend.Services.Api;
using WebApi.DTOs;

namespace AvrangNova.Frontend.Services.Ui;

public class ShoppingService(
    CartsApiService cartsApi,
    CartItemsApiService cartItemsApi,
    WishlistsApiService wishlistsApi,
    CurrentUserService currentUserService,
    DemoContentService demoContent)
{
    private readonly CartsApiService _cartsApi = cartsApi;
    private readonly CartItemsApiService _cartItemsApi = cartItemsApi;
    private readonly WishlistsApiService _wishlistsApi = wishlistsApi;
    private readonly CurrentUserService _currentUserService = currentUserService;
    private readonly DemoContentService _demoContent = demoContent;

    private readonly List<CartItemGetDto> _guestCartItems = [];
    private readonly List<WishlistGetDto> _guestWishlistItems = [];
    private int _nextGuestCartItemId = 1;
    private int _nextGuestWishlistId = 1;

    public async Task AddToWishlistAsync(int productId, CancellationToken ct = default)
    {
        if (await IsGuestAsync())
        {
            if (_guestWishlistItems.Any(x => x.ProductId == productId))
            {
                return;
            }

            var product = ResolveProduct(productId);
            _guestWishlistItems.Add(new WishlistGetDto
            {
                Id = _nextGuestWishlistId++,
                ProductId = productId,
                Product = new Product
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price
                }
            });
            return;
        }

        var userId = await RequireUserIdAsync();
        await _wishlistsApi.CreateAsync(new WishlistInsertDto { UserId = userId, ProductId = productId }, ct);
    }

    public async Task<Response<List<WishlistGetDto>>> GetWishlistAsync(CancellationToken ct = default)
    {
        if (await IsGuestAsync())
        {
            return new Response<List<WishlistGetDto>>(HttpStatusCode.OK, "Guest wishlist loaded.", _guestWishlistItems.ToList());
        }

        var email = await _currentUserService.GetEmailAsync();
        var userId = await _currentUserService.GetUserIdAsync();
        var all = await _wishlistsApi.GetAllAsync(ct);

        all.Data = (all.Data ?? [])
            .Where(w =>
                string.Equals(w.UserId, userId, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(w.User?.Email, email, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return all;
    }

    public Task<Response<string>> RemoveWishlistItemAsync(int wishlistId, CancellationToken ct = default)
    {
        if (_guestWishlistItems.RemoveAll(x => x.Id == wishlistId) > 0)
        {
            return Task.FromResult(new Response<string>(HttpStatusCode.OK, "Removed from wishlist."));
        }

        return _wishlistsApi.DeleteAsync(wishlistId, ct);
    }

    public async Task AddToCartAsync(int productId, int quantity = 1, CancellationToken ct = default)
    {
        if (await IsGuestAsync())
        {
            var existing = _guestCartItems.FirstOrDefault(x => x.Product?.Id == productId);
            if (existing is not null)
            {
                existing.Quantity += Math.Max(1, quantity);
                return;
            }

            _guestCartItems.Add(new CartItemGetDto
            {
                Id = _nextGuestCartItemId++,
                Quantity = Math.Max(1, quantity),
                Product = ResolveProduct(productId)
            });
            return;
        }

        var userCart = await EnsureCartAsync(ct);

        await _cartItemsApi.CreateAsync(new CartItemInsertDto
        {
            CartId = userCart.Id,
            ProductId = productId,
            Quantity = quantity
        }, ct);
    }

    public async Task<CartGetDto?> GetCurrentCartAsync(CancellationToken ct = default)
    {
        if (await IsGuestAsync())
        {
            return new CartGetDto
            {
                Id = -1,
                Items = _guestCartItems.ToList()
            };
        }

        var email = await _currentUserService.GetEmailAsync();
        var userId = await _currentUserService.GetUserIdAsync();
        var carts = await _cartsApi.GetAllAsync(ct);

        var cart = (carts.Data ?? []).FirstOrDefault(c =>
            string.Equals(c.User?.Email, email, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(c.User?.Id.ToString(), userId, StringComparison.OrdinalIgnoreCase));

        if (cart is null)
        {
            return null;
        }

        var fullCart = await _cartsApi.GetByIdAsync(cart.Id, ct);
        return fullCart.Data;
    }

    public Task<Response<string>> RemoveCartItemAsync(int cartItemId, CancellationToken ct = default)
    {
        if (_guestCartItems.RemoveAll(x => x.Id == cartItemId) > 0)
        {
            return Task.FromResult(new Response<string>(HttpStatusCode.OK, "Removed from cart."));
        }

        return _cartItemsApi.DeleteAsync(cartItemId, ct);
    }

    private async Task<CartGetDto> EnsureCartAsync(CancellationToken ct)
    {
        var userId = await RequireUserIdAsync();
        var existing = await GetCurrentCartAsync(ct);
        if (existing is not null)
        {
            return existing;
        }

        await _cartsApi.CreateAsync(new CartInsertDto { UserId = userId }, ct);

        var created = await GetCurrentCartAsync(ct);
        if (created is null)
        {
            throw new InvalidOperationException("Unable to create cart for current user.");
        }

        return created;
    }

    private async Task<string> RequireUserIdAsync()
    {
        var userId = await _currentUserService.GetUserIdAsync();
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("Login required.");
        }

        return userId;
    }

    private async Task<bool> IsGuestAsync()
    {
        var userId = await _currentUserService.GetUserIdAsync();
        return string.IsNullOrWhiteSpace(userId);
    }

    private ProductGetDto ResolveProduct(int productId)
    {
        return _demoContent.DemoProducts().FirstOrDefault(x => x.Id == productId)
            ?? new ProductGetDto
            {
                Id = productId,
                Name = $"Product #{productId}",
                Description = "Demo product",
                Price = 0
            };
    }
}
