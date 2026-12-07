using System.Linq.Expressions;
namespace FurnitureShop.Repositories;
public interface IRepo<T> where T : class
{
    /// <summary>Возвращает все записи для набора сущностей.</summary>
    Task<IEnumerable<T>> GetAllAsync();
    /// <summary>Находит запись по идентификатору и возвращает null, если запись отсутствует.</summary>
    Task<T?> GetByIdAsync(int id);
    /// <summary>Возвращает записи, удовлетворяющие переданному условию.</summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    /// <summary>Добавляет запись в контекст для последующего сохранения.</summary>
    Task AddAsync(T entity);
    /// <summary>Помечает запись как изменённую для последующего сохранения.</summary>
    void Update(T entity);
    /// <summary>Помечает запись для удаления при следующем сохранении.</summary>
    void Remove(T entity);
    /// <summary>Сохраняет изменения контекста и возвращает число изменённых записей.</summary>
    Task<int> SaveAsync();
}
