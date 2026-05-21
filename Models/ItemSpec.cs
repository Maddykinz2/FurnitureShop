namespace FurnitureShop.Models;
public class ItemSpec
{
    public int Id { get; set; }
    public string? Material { get; set; }
    public string? Colour { get; set; }
    public double? WeightKg { get; set; }
    public string? Dimensions { get; set; }
    public int WarrantyMonths { get; set; }
    public int FurnitureId { get; set; }
    public FurnitureItem? Furniture { get; set; }
}
