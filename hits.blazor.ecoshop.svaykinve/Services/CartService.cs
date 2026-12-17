using hits.blazor.ecoshop.svaykinve.Models;

namespace hits.blazor.ecoshop.svaykinve.Services;


public class CartService
{
    private readonly List<CartItem> _items = new();

    public event Action? Changed;

    public IReadOnlyList<CartItem> Items => _items;
    public int Count => _items.Sum(i => i.Quantity);
    public decimal Total => _items.Sum(i => i.Total);

    public void Add(Product product)
    {
        var item = _items.FirstOrDefault(i => i.Product.Id == product.Id);

        if (item == null)
        {
            _items.Add(new CartItem { Product = product, Quantity = 1 });
        }
        else
        {
            item.Quantity++;
        }

        Changed?.Invoke();
    }

    public void SetQuantity(int productId, int quantity)
    {
        var item = _items.FirstOrDefault(i => i.Product.Id == productId);
        if (item == null)
        {
            return;
        }

        if (quantity <= 0)
        {
            _items.Remove(item);
        }
        else
        {
            item.Quantity = quantity;
        }

        Changed?.Invoke();
    }

    public void Remove(int productId) => SetQuantity(productId, 0);

    public void Clear()
    {
        _items.Clear();
        Changed?.Invoke();
    }
}
