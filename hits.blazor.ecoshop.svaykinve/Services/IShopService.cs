using hits.blazor.ecoshop.svaykinve.Models;

namespace hits.blazor.ecoshop.svaykinve.Services;

public interface IShopService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Product>> GetProductsAsync(int? categoryId = null, string? search = null);
    Task<Product?> GetProductAsync(int id);
    Task AddReviewAsync(Review review);
    Task<Order> PlaceOrderAsync(Order order, IEnumerable<CartItem> items);
    Task<List<Order>> GetOrdersAsync();
}
