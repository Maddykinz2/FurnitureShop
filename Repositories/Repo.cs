using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
namespace FurnitureShop.Repositories;
public class Repo<T> : IRepo<T> where T : class
{
    protected readonly FurnitureContext _db;
    protected readonly DbSet<T> _set;
    /// <summary>Инициализирует компонент с зависимостями, необходимыми для его работы.</summary>
    public Repo(FurnitureContext db) { _db = db; _set = db.Set<T>(); }
    /// <summary>Возвращает все записи для набора сущностей.</summary>
    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
    /// <summary>Находит запись по идентификатору и возвращает null, если запись отсутствует.</summary>
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    /// <summary>Возвращает записи, удовлетворяющие переданному условию.</summary>
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _set.Where(predicate).ToListAsync();
    /// <summary>Добавляет запись в контекст для последующего сохранения.</summary>
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    /// <summary>Помечает запись как изменённую для последующего сохранения.</summary>
    public void Update(T entity) => _db.Entry(entity).State = EntityState.Modified;
    /// <summary>Помечает запись для удаления при следующем сохранении.</summary>
    public void Remove(T entity) => _set.Remove(entity);
    /// <summary>Сохраняет изменения контекста и возвращает число изменённых записей.</summary>
    public async Task<int> SaveAsync() => await _db.SaveChangesAsync();
}
