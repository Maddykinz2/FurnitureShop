using FurnitureShop.Models;
using FurnitureShop.Repositories;
namespace FurnitureShop.Services;
public interface IFurnitureService
{
    /// <summary>Возвращает все записи для каталога мебели.</summary>
    Task<IEnumerable<FurnitureItem>> GetAllAsync();
    /// <summary>Находит запись по идентификатору и возвращает null, если запись отсутствует.</summary>
    Task<FurnitureItem?> GetByIdAsync(int id);
    /// <summary>Возвращает товары, относящиеся к указанной комнате.</summary>
    Task<IEnumerable<FurnitureItem>> GetByCategoryAsync(int roomId);
}
public class FurnitureService : IFurnitureService
{
    private readonly IProductRepo _repo;
    /// <summary>Инициализирует компонент с зависимостями, необходимыми для его работы.</summary>
    public FurnitureService(IProductRepo repo) => _repo = repo;
    /// <summary>Возвращает все записи для каталога мебели.</summary>
    public Task<IEnumerable<FurnitureItem>> GetAllAsync() => _repo.GetAllWithRoomAsync();
    /// <summary>Находит запись по идентификатору и возвращает null, если запись отсутствует.</summary>
    public Task<FurnitureItem?> GetByIdAsync(int id) => _repo.GetByIdWithSpecAsync(id);
    /// <summary>Возвращает товары, относящиеся к указанной комнате.</summary>
    public Task<IEnumerable<FurnitureItem>> GetByCategoryAsync(int roomId) => _repo.GetByRoomAsync(roomId);
}
