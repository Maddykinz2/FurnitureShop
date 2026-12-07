using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
using FurnitureShop.Models;
namespace FurnitureShop.Repositories;
public interface IProductRepo : IRepo<FurnitureItem>
{
    /// <summary>Возвращает список товаров с их категориями.</summary>
    Task<IEnumerable<FurnitureItem>> GetAllWithRoomAsync();
    /// <summary>Находит товар по идентификатору и загружает его характеристики.</summary>
    Task<FurnitureItem?> GetByIdWithSpecAsync(int id);
    /// <summary>Возвращает товары, относящиеся к указанной комнате.</summary>
    Task<IEnumerable<FurnitureItem>> GetByRoomAsync(int roomId);
}
public class ProductRepo : Repo<FurnitureItem>, IProductRepo
{
    /// <summary>Инициализирует компонент с зависимостями, необходимыми для его работы.</summary>
    public ProductRepo(FurnitureContext db) : base(db) { }
    /// <summary>Возвращает список товаров с их категориями.</summary>
    public async Task<IEnumerable<FurnitureItem>> GetAllWithRoomAsync()
        => await _db.Furniture.Include(f => f.Room).AsNoTracking().ToListAsync();
    /// <summary>Находит товар по идентификатору и загружает его характеристики.</summary>
    public async Task<FurnitureItem?> GetByIdWithSpecAsync(int id)
        => await _db.Furniture.Include(f => f.Room).Include(f => f.Spec).FirstOrDefaultAsync(f => f.Id == id);
    /// <summary>Возвращает товары, относящиеся к указанной комнате.</summary>
    public async Task<IEnumerable<FurnitureItem>> GetByRoomAsync(int roomId)
        => await _db.Furniture.Include(f => f.Room).Where(f => f.RoomId == roomId).AsNoTracking().ToListAsync();
}
