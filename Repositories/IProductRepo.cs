using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
using FurnitureShop.Models;
namespace FurnitureShop.Repositories;
public interface IProductRepo : IRepo<FurnitureItem>
{
    Task<IEnumerable<FurnitureItem>> GetAllWithRoomAsync();
    Task<FurnitureItem?> GetByIdWithSpecAsync(int id);
    Task<IEnumerable<FurnitureItem>> GetByRoomAsync(int roomId);
}
public class ProductRepo : Repo<FurnitureItem>, IProductRepo
{
    public ProductRepo(FurnitureContext db) : base(db) { }
    public async Task<IEnumerable<FurnitureItem>> GetAllWithRoomAsync()
        => await _db.Furniture.Include(f => f.Room).AsNoTracking().ToListAsync();
    public async Task<FurnitureItem?> GetByIdWithSpecAsync(int id)
        => await _db.Furniture.Include(f => f.Room).Include(f => f.Spec).FirstOrDefaultAsync(f => f.Id == id);
    public async Task<IEnumerable<FurnitureItem>> GetByRoomAsync(int roomId)
        => await _db.Furniture.Include(f => f.Room).Where(f => f.RoomId == roomId).AsNoTracking().ToListAsync();
}
