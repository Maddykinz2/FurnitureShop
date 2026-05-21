using FurnitureShop.Data;
using FurnitureShop.Models;
using Microsoft.EntityFrameworkCore;
namespace FurnitureShop.Services;
public interface IRoomService
{
    Task<IEnumerable<RoomCategory>> GetAllAsync();
}
public class RoomService : IRoomService
{
    private readonly FurnitureContext _db;
    public RoomService(FurnitureContext db) => _db = db;
    public async Task<IEnumerable<RoomCategory>> GetAllAsync() => await _db.Rooms.AsNoTracking().ToListAsync();
}
