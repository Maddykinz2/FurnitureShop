namespace FurnitureShop.Models;
public class DealLine
{
    public int Id { get; set; }
    public int Count { get; set; }
    public decimal PriceSnapshot { get; set; }
    public int DealId { get; set; }
    public int FurnitureId { get; set; }
    public Deal? Deal { get; set; }
    public FurnitureItem? Furniture { get; set; }
    public decimal LineAmount => Count * PriceSnapshot;
}
