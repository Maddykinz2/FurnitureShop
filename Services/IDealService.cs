using FurnitureShop.Data;
using FurnitureShop.Models;
using FurnitureShop.Repositories;
namespace FurnitureShop.Services;
public interface IDealService
{
    Task<IEnumerable<Deal>> GetAllAsync();
    Task<Deal?> GetByIdAsync(int id);
    Task<IEnumerable<Deal>> GetByCustomerAsync(int customerId);
    Task<Deal> CreateFromCartAsync(int customerId, string deliveryAddress);
    Task UpdateStatusAsync(int dealId, DealStatus status);
}
public class DealService : IDealService
{
    private readonly IDealRepo _dealRepo;
    private readonly ICartService _cartService;
    private readonly FurnitureContext _db;
    public DealService(IDealRepo dealRepo, ICartService cart, FurnitureContext db) { _dealRepo = dealRepo; _cartService = cart; _db = db; }
    public Task<IEnumerable<Deal>> GetAllAsync() => _dealRepo.GetAllWithLinesAsync();
    public Task<Deal?> GetByIdAsync(int id) => _dealRepo.GetByIdWithLinesAsync(id);
    public Task<IEnumerable<Deal>> GetByCustomerAsync(int customerId) => _dealRepo.GetByCustomerAsync(customerId);
    public async Task<Deal> CreateFromCartAsync(int customerId, string deliveryAddress)
    {
        var cartItems = (await _cartService.GetCartAsync(customerId)).ToList();
        if (!cartItems.Any()) throw new InvalidOperationException("Корзина пуста");
        var deal = new Deal
        {
            CustomerId = customerId,
            DeliveryAddress = deliveryAddress,
            Status = DealStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            Lines = cartItems.Select(e => new DealLine
            {
                FurnitureId = e.FurnitureId,
                Count = e.Count,
                PriceSnapshot = e.Furniture!.Price
            }).ToList()
        };
        deal.TotalAmount = deal.Lines.Sum(l => l.Count * l.PriceSnapshot);
        foreach (var e in cartItems)
        {
            var item = await _db.Furniture.FindAsync(e.FurnitureId);
            if (item != null)
            {
                if (item.Stock < e.Count) throw new InvalidOperationException($"Недостаточно товара '{item.Name}' на складе");
                item.Stock -= e.Count;
            }
        }
        await _dealRepo.AddAsync(deal);
        await _dealRepo.SaveAsync();
        await _cartService.ClearCartAsync(customerId);
        return deal;
    }
    public async Task UpdateStatusAsync(int dealId, DealStatus status)
    {
        var deal = await _db.Deals.FindAsync(dealId);
        if (deal is null) return;
        deal.Status = status;
        await _db.SaveChangesAsync();
    }
}
