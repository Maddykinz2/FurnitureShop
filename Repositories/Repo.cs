using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
namespace FurnitureShop.Repositories;
public class Repo<T> : IRepo<T> where T : class
{
    protected readonly FurnitureContext _db;
    protected readonly DbSet<T> _set;
    public Repo(FurnitureContext db) { _db = db; _set = db.Set<T>(); }
    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _set.Where(predicate).ToListAsync();
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _db.Entry(entity).State = EntityState.Modified;
    public void Remove(T entity) => _set.Remove(entity);
    public async Task<int> SaveAsync() => await _db.SaveChangesAsync();
}
