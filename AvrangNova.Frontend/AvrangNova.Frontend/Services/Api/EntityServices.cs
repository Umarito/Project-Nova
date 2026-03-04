using AvrangNova.Frontend.Models;
using WebApi.DTOs;

namespace AvrangNova.Frontend.Services.Api;

public abstract class CrudApiServiceBase<TGet, TInsert, TUpdate>(BackendApiClient apiClient, string endpoint)
{
    protected readonly BackendApiClient ApiClient = apiClient;
    protected readonly string Endpoint = endpoint;

    public Task<Response<string>> CreateAsync(TInsert dto, CancellationToken ct = default) =>
        ApiClient.PostAsync<Response<string>>(Endpoint, dto!, ct);

    public Task<Response<string>> UpdateAsync(int id, TUpdate dto, CancellationToken ct = default) =>
        ApiClient.PutAsync<Response<string>>($"{Endpoint}/{id}", dto!, ct);

    public Task<Response<string>> DeleteAsync(int id, CancellationToken ct = default) =>
        ApiClient.DeleteAsync<Response<string>>($"{Endpoint}/{id}", ct);

    public Task<Response<TGet>> GetByIdAsync(int id, CancellationToken ct = default) =>
        ApiClient.GetAsync<Response<TGet>>($"{Endpoint}/{id}", (object?)null, ct);
}

public abstract class PagedCrudApiServiceBase<TGet, TInsert, TUpdate, TFilter>(
    BackendApiClient apiClient,
    string endpoint)
    : CrudApiServiceBase<TGet, TInsert, TUpdate>(apiClient, endpoint)
{
    public Task<PagedResult<TGet>> GetAllAsync(TFilter filter, PagedQuery query, CancellationToken ct = default) =>
        ApiClient.GetAsync<PagedResult<TGet>>(Endpoint, filter!, query, ct);
}

public abstract class ListCrudApiServiceBase<TGet, TInsert, TUpdate>(
    BackendApiClient apiClient,
    string endpoint)
    : CrudApiServiceBase<TGet, TInsert, TUpdate>(apiClient, endpoint)
{
    public Task<Response<List<TGet>>> GetAllAsync(CancellationToken ct = default) =>
        ApiClient.GetAsync<Response<List<TGet>>>(Endpoint, (object?)null, ct);
}

public class AttributesApiService(BackendApiClient client) : PagedCrudApiServiceBase<AttributeGetDto, AttributeInsertDto, AttributeUpdateDto, AttributeFilter>(client, "/api/Attributes");
public class BannersApiService(BackendApiClient client) : PagedCrudApiServiceBase<BannerGetDto, BannerInsertDto, BannerUpdateDto, BannerFilter>(client, "/api/Banners");
public class BrandsApiService(BackendApiClient client) : PagedCrudApiServiceBase<BrandGetDto, BrandInsertDto, BrandUpdateDto, BrandFilter>(client, "/api/Brands");
public class CartItemsApiService(BackendApiClient client) : PagedCrudApiServiceBase<CartItemGetDto, CartItemInsertDto, CartItemUpdateDto, CartItemFilter>(client, "/api/CartItems");
public class CartsApiService(BackendApiClient client) : ListCrudApiServiceBase<CartGetDto, CartInsertDto, CartUpdateDto>(client, "/api/Carts");
public class CategoriesApiService(BackendApiClient client) : PagedCrudApiServiceBase<CategoryGetDto, CategoryInsertDto, CategoryUpdateDto, CategoryFilter>(client, "/api/Categories");
public class CitiesApiService(BackendApiClient client) : PagedCrudApiServiceBase<CityGetDto, CityInsertDto, CityUpdateDto, CityFilter>(client, "/api/Cities");
public class ContactMessagesApiService(BackendApiClient client) : ListCrudApiServiceBase<ContactMessageGetDto, ContactMessageInsertDto, ContactMessageUpdateDto>(client, "/api/ContactMessages");
public class InstallmentsApiService(BackendApiClient client) : PagedCrudApiServiceBase<InstallmentGetDto, InstallmentInsertDto, InstallmentUpdateDto, InstallmentFilter>(client, "/api/Installments");
public class OrderItemsApiService(BackendApiClient client) : PagedCrudApiServiceBase<OrderItemGetDto, OrderItemInsertDto, OrderItemUpdateDto, OrderItemFilter>(client, "/api/OrderItems");
public class OrdersApiService(BackendApiClient client) : PagedCrudApiServiceBase<OrderGetDto, OrderInsertDto, OrderUpdateDto, OrderFilter>(client, "/api/Orders");
public class PagesApiService(BackendApiClient client) : PagedCrudApiServiceBase<PageGetDto, PageInsertDto, PageUpdateDto, PageSMSFilter>(client, "/api/Pages");
public class ProductAttributesApiService(BackendApiClient client) : PagedCrudApiServiceBase<ProductAttributeGetDto, ProductAttributeInsertDto, ProductAttributeUpdateDto, ProductAttributeFilter>(client, "/api/ProductAttributes");
public class ProductImagesApiService(BackendApiClient client) : PagedCrudApiServiceBase<ProductImageGetDto, ProductImageInsertDto, ProductImageUpdateDto, ProductImageFilter>(client, "/api/ProductImages");
public class ProductsApiService(BackendApiClient client) : PagedCrudApiServiceBase<ProductGetDto, ProductInsertDto, ProductUpdateDto, ProductFilter>(client, "/api/Products");
public class ReviewsApiService(BackendApiClient client) : PagedCrudApiServiceBase<ReviewGetDto, ReviewInsertDto, ReviewUpdateDto, ReviewFilter>(client, "/api/Reviews");
public class StoreLocationsApiService(BackendApiClient client) : PagedCrudApiServiceBase<StoreLocationGetDto, StoreLocationInsertDto, StoreLocationUpdateDto, StoreLocationFilter>(client, "/api/StoreLocations");
public class UsersApiService(BackendApiClient client) : PagedCrudApiServiceBase<UserGetDto, UserInsertDto, UserUpdateDto, UserFilter>(client, "/api/Users");
public class WishlistsApiService(BackendApiClient client) : ListCrudApiServiceBase<WishlistGetDto, WishlistInsertDto, WishlistUpdateDto>(client, "/api/Wishlists");

public class MailTestingApiService(BackendApiClient client)
{
    private readonly BackendApiClient _client = client;

    public Task<object> SendTestEmailAsync(CancellationToken ct = default) =>
        _client.PostAsync<object>("/api/MailTesting", new { }, ct);

    public Task<object> ForgotPasswordAsync(ForgotPasswordDto dto, CancellationToken ct = default) =>
        _client.PostAsync<object>("/api/MailTesting/forgot-password", dto, ct);

    public Task<object> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default) =>
        _client.PostAsync<object>("/api/MailTesting/reset-password", dto, ct);
}

public class ApiCoverageService(
    AttributesApiService attributes,
    BannersApiService banners,
    BrandsApiService brands,
    CartItemsApiService cartItems,
    CartsApiService carts,
    CategoriesApiService categories,
    CitiesApiService cities,
    ContactMessagesApiService contacts,
    InstallmentsApiService installments,
    OrderItemsApiService orderItems,
    OrdersApiService orders,
    PagesApiService pages,
    ProductAttributesApiService productAttributes,
    ProductImagesApiService productImages,
    ProductsApiService products,
    ReviewsApiService reviews,
    StoreLocationsApiService stores,
    UsersApiService users,
    WishlistsApiService wishlists)
{
    public async Task<Dictionary<string, string>> PingAllAsync(CancellationToken ct = default)
    {
        var report = new Dictionary<string, string>();

        await ExecuteAsync("Attributes", async () => await attributes.GetAllAsync(new AttributeFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Banners", async () => await banners.GetAllAsync(new BannerFilter { ImageUrl = string.Empty }, new PagedQuery(), ct), report);
        await ExecuteAsync("Brands", async () => await brands.GetAllAsync(new BrandFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("CartItems", async () => await cartItems.GetAllAsync(new CartItemFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Carts", async () => await carts.GetAllAsync(ct), report);
        await ExecuteAsync("Categories", async () => await categories.GetAllAsync(new CategoryFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Cities", async () => await cities.GetAllAsync(new CityFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("ContactMessages", async () => await contacts.GetAllAsync(ct), report);
        await ExecuteAsync("Installments", async () => await installments.GetAllAsync(new InstallmentFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("OrderItems", async () => await orderItems.GetAllAsync(new OrderItemFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Orders", async () => await orders.GetAllAsync(new OrderFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Pages", async () => await pages.GetAllAsync(new PageSMSFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("ProductAttributes", async () => await productAttributes.GetAllAsync(new ProductAttributeFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("ProductImages", async () => await productImages.GetAllAsync(new ProductImageFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Products", async () => await products.GetAllAsync(new ProductFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Reviews", async () => await reviews.GetAllAsync(new ReviewFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("StoreLocations", async () => await stores.GetAllAsync(new StoreLocationFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Users", async () => await users.GetAllAsync(new UserFilter(), new PagedQuery(), ct), report);
        await ExecuteAsync("Wishlists", async () => await wishlists.GetAllAsync(ct), report);

        return report;
    }

    private static async Task ExecuteAsync(string key, Func<Task> action, IDictionary<string, string> report)
    {
        try
        {
            await action();
            report[key] = "Connected";
        }
        catch (Exception ex)
        {
            report[key] = $"Error: {ex.Message}";
        }
    }
}
