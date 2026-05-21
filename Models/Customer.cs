namespace FurnitureShop.Models;
public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public DateTime RegisteredAt { get; set; }
    public ICollection<Deal> Deals { get; set; } = new List<Deal>();
    public ICollection<CartEntry> CartEntries { get; set; } = new List<CartEntry>();
}
