using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
using FurnitureShop.Models;
namespace FurnitureShop.Services;
public interface ICartService
{
    /// <summary>Возвращает позиции корзины покупателя вместе с товарами.</summary>
    Task<IEnumerable<CartEntry>> GetCartAsync(int customerId);
    /// <summary>Добавляет товар в корзину или увеличивает количество существующей позиции.</summary>
    Task PutInCartAsync(int customerId, int furnitureId, int count = 1);
    /// <summary>Меняет количество товара и удаляет позицию при неположительном количестве.</summary>
    Task SetQuantityAsync(int entryId, int count);
    /// <summary>Удаляет указанную позицию корзины.</summary>
    Task DropLineAsync(int entryId);
    /// <summary>Удаляет все позиции корзины указанного покупателя.</summary>
    Task ClearCartAsync(int customerId);
    /// <summary>Рассчитывает стоимость корзины по текущим ценам товаров.</summary>
    Task<decimal> CalcSumAsync(int customerId);
}
public class CartService : ICartService
{
    private readonly FurnitureContext _db;
    /// <summary>Инициализирует компонент с зависимостями, необходимыми для его работы.</summary>
    public CartService(FurnitureContext db) => _db = db;
    /// <summary>Возвращает позиции корзины покупателя вместе с товарами.</summary>
    public async Task<IEnumerable<CartEntry>> GetCartAsync(int customerId)
        => await _db.CartEntries.Include(e => e.Furniture).Where(e => e.CustomerId == customerId).ToListAsync();
    /// <summary>Добавляет товар в корзину или увеличивает количество существующей позиции.</summary>
    public async Task PutInCartAsync(int customerId, int furnitureId, int count = 1)
    {
        var existing = await _db.CartEntries.FirstOrDefaultAsync(e => e.CustomerId == customerId && e.FurnitureId == furnitureId);
        if (existing != null) existing.Count += count;
        else await _db.CartEntries.AddAsync(new CartEntry { CustomerId = customerId, FurnitureId = furnitureId, Count = count, SavedAt = DateTime.UtcNow });
        await _db.SaveChangesAsync();
    }
    /// <summary>Меняет количество товара и удаляет позицию при неположительном количестве.</summary>
    public async Task SetQuantityAsync(int entryId, int count)
    {
        var entry = await _db.CartEntries.FindAsync(entryId);
        if (entry is null) return;
        if (count <= 0) _db.CartEntries.Remove(entry);
        else entry.Count = count;
        await _db.SaveChangesAsync();
    }
    /// <summary>Удаляет указанную позицию корзины.</summary>
    public async Task DropLineAsync(int entryId)
    {
        var entry = await _db.CartEntries.FindAsync(entryId);
        if (entry is null) return;
        _db.CartEntries.Remove(entry);
        await _db.SaveChangesAsync();
    }
    /// <summary>Удаляет все позиции корзины указанного покупателя.</summary>
    public async Task ClearCartAsync(int customerId)
    {
        _db.CartEntries.RemoveRange(_db.CartEntries.Where(e => e.CustomerId == customerId));
        await _db.SaveChangesAsync();
    }
    /// <summary>Рассчитывает стоимость корзины по текущим ценам товаров.</summary>
    public async Task<decimal> CalcSumAsync(int customerId)
        { var entries = await _db.CartEntries.Include(e => e.Furniture).Where(e => e.CustomerId == customerId).ToListAsync(); return entries.Sum(e => e.Count * e.Furniture!.Price); }
}
