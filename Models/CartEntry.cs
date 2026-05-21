namespace FurnitureShop.Models;
public class CartEntry
{
    public int Id { get; set; }
    public int Count { get; set; }
    public DateTime SavedAt { get; set; }
    public int CustomerId { get; set; }
    public int FurnitureId { get; set; }
    public Customer? Customer { get; set; }
    public FurnitureItem? Furniture { get; set; }
}
