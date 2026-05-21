namespace FurnitureShop.Models;
public enum DealStatus { Pending, Confirmed, Dispatched, Delivered, Cancelled }
public class Deal
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DealStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string? DeliveryAddress { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public ICollection<DealLine> Lines { get; set; } = new List<DealLine>();
}
