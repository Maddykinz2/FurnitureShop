using FurnitureShop.Data;
using FurnitureShop.Models;
using FurnitureShop.Repositories;
namespace FurnitureShop.Services;
public interface IDealService
{
    /// <summary>Возвращает все записи для истории заказов.</summary>
    Task<IEnumerable<Deal>> GetAllAsync();
    /// <summary>Находит запись по идентификатору и возвращает null, если запись отсутствует.</summary>
    Task<Deal?> GetByIdAsync(int id);
    /// <summary>Возвращает заказы указанного покупателя.</summary>
    Task<IEnumerable<Deal>> GetByCustomerAsync(int customerId);
    /// <summary>Создаёт заказ из корзины, проверяет остатки и фиксирует цены покупки.</summary>
    Task<Deal> CreateFromCartAsync(int customerId, string deliveryAddress);
    /// <summary>Сохраняет указанный статус существующего заказа.</summary>
    Task UpdateStatusAsync(int dealId, DealStatus status);
}
public class DealService : IDealService
{
    private readonly IDealRepo _dealRepo;
    private readonly ICartService _cartService;
    private readonly FurnitureContext _db;
    /// <summary>Инициализирует компонент с зависимостями, необходимыми для его работы.</summary>
    public DealService(IDealRepo dealRepo, ICartService cart, FurnitureContext db) { _dealRepo = dealRepo; _cartService = cart; _db = db; }
    /// <summary>Возвращает все записи для истории заказов.</summary>
    public Task<IEnumerable<Deal>> GetAllAsync() => _dealRepo.GetAllWithLinesAsync();
    /// <summary>Находит запись по идентификатору и возвращает null, если запись отсутствует.</summary>
    public Task<Deal?> GetByIdAsync(int id) => _dealRepo.GetByIdWithLinesAsync(id);
    /// <summary>Возвращает заказы указанного покупателя.</summary>
    public Task<IEnumerable<Deal>> GetByCustomerAsync(int customerId) => _dealRepo.GetByCustomerAsync(customerId);
    /// <summary>Создаёт заказ из корзины, проверяет остатки и фиксирует цены покупки.</summary>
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
    /// <summary>Сохраняет указанный статус существующего заказа.</summary>
    public async Task UpdateStatusAsync(int dealId, DealStatus status)
    {
        var deal = await _db.Deals.FindAsync(dealId);
        if (deal is null) return;
        deal.Status = status;
        await _db.SaveChangesAsync();
    }
}
