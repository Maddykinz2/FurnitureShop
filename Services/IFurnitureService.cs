using FurnitureShop.Models;
using FurnitureShop.Repositories;
namespace FurnitureShop.Services;
public interface IFurnitureService
{
    Task<IEnumerable<FurnitureItem>> GetAllAsync();
    Task<FurnitureItem?> GetByIdAsync(int id);
    Task<IEnumerable<FurnitureItem>> GetByCategoryAsync(int roomId);
}
public class FurnitureService : IFurnitureService
{
    private readonly IProductRepo _repo;
    public FurnitureService(IProductRepo repo) => _repo = repo;
    public Task<IEnumerable<FurnitureItem>> GetAllAsync() => _repo.GetAllWithRoomAsync();
    public Task<FurnitureItem?> GetByIdAsync(int id) => _repo.GetByIdWithSpecAsync(id);
    public Task<IEnumerable<FurnitureItem>> GetByCategoryAsync(int roomId) => _repo.GetByRoomAsync(roomId);
}
