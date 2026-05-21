using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
using FurnitureShop.Models;
namespace FurnitureShop.Services;
public interface ICartService
{
    Task<IEnumerable<CartEntry>> GetCartAsync(int customerId);
    Task PutInCartAsync(int customerId, int furnitureId, int count = 1);
    Task SetQuantityAsync(int entryId, int count);
    Task DropLineAsync(int entryId);
    Task ClearCartAsync(int customerId);
    Task<decimal> CalcSumAsync(int customerId);
}
public class CartService : ICartService
{
    private readonly FurnitureContext _db;
    public CartService(FurnitureContext db) => _db = db;
    public async Task<IEnumerable<CartEntry>> GetCartAsync(int customerId)
        => await _db.CartEntries.Include(e => e.Furniture).Where(e => e.CustomerId == customerId).ToListAsync();
    public async Task PutInCartAsync(int customerId, int furnitureId, int count = 1)
    {
        var existing = await _db.CartEntries.FirstOrDefaultAsync(e => e.CustomerId == customerId && e.FurnitureId == furnitureId);
        if (existing != null) existing.Count += count;
        else await _db.CartEntries.AddAsync(new CartEntry { CustomerId = customerId, FurnitureId = furnitureId, Count = count, SavedAt = DateTime.UtcNow });
        await _db.SaveChangesAsync();
    }
    public async Task SetQuantityAsync(int entryId, int count)
    {
        var entry = await _db.CartEntries.FindAsync(entryId);
        if (entry is null) return;
        if (count <= 0) _db.CartEntries.Remove(entry);
        else entry.Count = count;
        await _db.SaveChangesAsync();
    }
    public async Task DropLineAsync(int entryId)
    {
        var entry = await _db.CartEntries.FindAsync(entryId);
        if (entry is null) return;
        _db.CartEntries.Remove(entry);
        await _db.SaveChangesAsync();
    }
    public async Task ClearCartAsync(int customerId)
    {
        _db.CartEntries.RemoveRange(_db.CartEntries.Where(e => e.CustomerId == customerId));
        await _db.SaveChangesAsync();
    }
    public async Task<decimal> CalcSumAsync(int customerId)
        => await _db.CartEntries.Where(e => e.CustomerId == customerId).SumAsync(e => e.Count * e.Furniture!.Price);
}
