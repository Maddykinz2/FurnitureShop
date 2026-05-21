namespace FurnitureShop.Models;
public class FurnitureItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? PhotoUrl { get; set; }
    public DateTime AddedOn { get; set; }
    public int RoomId { get; set; }
    public RoomCategory? Room { get; set; }
    public ItemSpec? Spec { get; set; }
    public ICollection<DealLine> DealLines { get; set; } = new List<DealLine>();
    public ICollection<CartEntry> CartEntries { get; set; } = new List<CartEntry>();
}
