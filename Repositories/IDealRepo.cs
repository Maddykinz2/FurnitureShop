using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
using FurnitureShop.Models;
namespace FurnitureShop.Repositories;
public interface IDealRepo : IRepo<Deal>
{
    /// <summary>Возвращает заказы с их позициями.</summary>
    Task<IEnumerable<Deal>> GetAllWithLinesAsync();
    /// <summary>Находит заказ по идентификатору и загружает его позиции.</summary>
    Task<Deal?> GetByIdWithLinesAsync(int id);
    /// <summary>Возвращает заказы указанного покупателя.</summary>
    Task<IEnumerable<Deal>> GetByCustomerAsync(int customerId);
}
public class DealRepo : Repo<Deal>, IDealRepo
{
    /// <summary>Инициализирует компонент с зависимостями, необходимыми для его работы.</summary>
    public DealRepo(FurnitureContext db) : base(db) { }
    /// <summary>Возвращает заказы с их позициями.</summary>
    public async Task<IEnumerable<Deal>> GetAllWithLinesAsync()
        => await _db.Deals.Include(d => d.Customer).Include(d => d.Lines).ThenInclude(l => l.Furniture)
            .OrderByDescending(d => d.CreatedAt).ToListAsync();
    /// <summary>Находит заказ по идентификатору и загружает его позиции.</summary>
    public async Task<Deal?> GetByIdWithLinesAsync(int id)
        => await _db.Deals.Include(d => d.Customer).Include(d => d.Lines).ThenInclude(l => l.Furniture)
            .FirstOrDefaultAsync(d => d.Id == id);
    /// <summary>Возвращает заказы указанного покупателя.</summary>
    public async Task<IEnumerable<Deal>> GetByCustomerAsync(int customerId)
        => await _db.Deals.Include(d => d.Lines).ThenInclude(l => l.Furniture)
            .Where(d => d.CustomerId == customerId).OrderByDescending(d => d.CreatedAt).ToListAsync();
}
