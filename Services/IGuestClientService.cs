using Microsoft.EntityFrameworkCore;
using FurnitureShop.Data;
using FurnitureShop.Models;
namespace FurnitureShop.Services;
public interface IGuestClientService
{
    /// <summary>Возвращает демонстрационного покупателя, создавая его при первом обращении.</summary>
    Task<Customer> GetCurrentClientAsync();
}
public class GuestClientService : IGuestClientService
{
    private readonly FurnitureContext _db;
    private const string GuestEmail = "guest@furnitureshop.local";
    /// <summary>Инициализирует компонент с зависимостями, необходимыми для его работы.</summary>
    public GuestClientService(FurnitureContext db) => _db = db;
    /// <summary>Возвращает демонстрационного покупателя, создавая его при первом обращении.</summary>
    public async Task<Customer> GetCurrentClientAsync()
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Email == GuestEmail);
        if (customer == null)
        {
            customer = new Customer { FullName = "Гость", Email = GuestEmail, RegisteredAt = DateTime.UtcNow };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
        }
        return customer;
    }
}
