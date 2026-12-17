using Microsoft.AspNetCore.SignalR;
using ProductSignalRDemo.Hubs;
using ProductSignalRDemo.Models;

namespace ProductSignalRDemo.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new();
    private readonly IHubContext<ProductHub> _hubContext;

    public ProductService(IHubContext<ProductHub> hubContext) => _hubContext = hubContext;

    public IEnumerable<Product> GetAll() => _products.AsReadOnly();

    public async Task AddAsync(Product product)
    {
        product.Id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
        _products.Add(product);
        await BroadcastProductAsync(product);
    }

    public async Task UpdateAsync(Product product)
    {
        var existing = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existing is null) return;

        existing.Name = product.Name;
        existing.Price = product.Price;
        await BroadcastProductAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return;

        _products.Remove(product);
        await _hubContext.Clients.All.SendAsync("RemoveProduct", id);
    }

    private Task BroadcastProductAsync(Product product) =>
        _hubContext.Clients.All.SendAsync("ReceiveProduct", new ProductDto(product.Id, product.Name, product.Price));
}
