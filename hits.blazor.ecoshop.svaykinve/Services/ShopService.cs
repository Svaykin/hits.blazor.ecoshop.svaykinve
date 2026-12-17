using hits.blazor.ecoshop.svaykinve.Data;
using hits.blazor.ecoshop.svaykinve.Models;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.ecoshop.svaykinve.Services;

public class ShopService(IDbContextFactory<AppDbContext> factory) : IShopService
{
    public async Task<List<Category>> GetCategoriesAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<List<Product>> GetProductsAsync(int? categoryId = null, string? search = null)
    {
        await using var db = await factory.CreateDbContextAsync();

        IQueryable<Product> query = db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Reviews);

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            query = query.Where(p => p.Name.Contains(text));
        }

        return await query.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();

        return await db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddReviewAsync(Review review)
    {
        await using var db = await factory.CreateDbContextAsync();

        review.CreatedDate = DateTime.Now;
        db.Reviews.Add(review);
        await db.SaveChangesAsync();
    }

    public async Task<Order> PlaceOrderAsync(Order order, IEnumerable<CartItem> items)
    {
        await using var db = await factory.CreateDbContextAsync();

        var newOrder = new Order
        {
            CustomerName = order.CustomerName.Trim(),
            Phone = order.Phone.Trim(),
            Address = order.Address.Trim(),
            CreatedDate = DateTime.Now
        };

        foreach (var item in items)
        {
            newOrder.Items.Add(new OrderItem
            {
                ProductId = item.Product.Id,
                ProductName = item.Product.Name,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity
            });
        }

        db.Orders.Add(newOrder);
        await db.SaveChangesAsync();

        return newOrder;
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        await using var db = await factory.CreateDbContextAsync();

        return await db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedDate)
            .ToListAsync();
    }
}
