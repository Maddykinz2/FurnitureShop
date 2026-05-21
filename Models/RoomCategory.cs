namespace FurnitureShop.Models;
public class RoomCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public ICollection<FurnitureItem> Products { get; set; } = new List<FurnitureItem>();
}
