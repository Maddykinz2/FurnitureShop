using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
using FurnitureShop.Models;
namespace FurnitureShop.Repositories;
public interface IDealRepo : IRepo<Deal>
{
    Task<IEnumerable<Deal>> GetAllWithLinesAsync();
    Task<Deal?> GetByIdWithLinesAsync(int id);
    Task<IEnumerable<Deal>> GetByCustomerAsync(int customerId);
}
public class DealRepo : Repo<Deal>, IDealRepo
{
    public DealRepo(FurnitureContext db) : base(db) { }
    public async Task<IEnumerable<Deal>> GetAllWithLinesAsync()
        => await _db.Deals.Include(d => d.Customer).Include(d => d.Lines).ThenInclude(l => l.Furniture)
            .OrderByDescending(d => d.CreatedAt).ToListAsync();
    public async Task<Deal?> GetByIdWithLinesAsync(int id)
        => await _db.Deals.Include(d => d.Customer).Include(d => d.Lines).ThenInclude(l => l.Furniture)
            .FirstOrDefaultAsync(d => d.Id == id);
    public async Task<IEnumerable<Deal>> GetByCustomerAsync(int customerId)
        => await _db.Deals.Include(d => d.Lines).ThenInclude(l => l.Furniture)
            .Where(d => d.CustomerId == customerId).OrderByDescending(d => d.CreatedAt).ToListAsync();
}
