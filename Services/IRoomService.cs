using FurnitureShop.Data;
using FurnitureShop.Models;
using Microsoft.EntityFrameworkCore;
namespace FurnitureShop.Services;
public interface IRoomService
{
    /// <summary>Возвращает все записи для справочника комнат.</summary>
    Task<IEnumerable<RoomCategory>> GetAllAsync();
}
public class RoomService : IRoomService
{
    private readonly FurnitureContext _db;
    /// <summary>Инициализирует компонент с зависимостями, необходимыми для его работы.</summary>
    public RoomService(FurnitureContext db) => _db = db;
    /// <summary>Возвращает все записи для справочника комнат.</summary>
    public async Task<IEnumerable<RoomCategory>> GetAllAsync() => await _db.Rooms.AsNoTracking().ToListAsync();
}
