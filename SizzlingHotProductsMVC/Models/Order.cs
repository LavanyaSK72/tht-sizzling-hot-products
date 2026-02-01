namespace SizzlingHotProductsMVC.Models;

public class Order
{
    public string? OrderId { get; set; }
    public string? CustomerId { get; set; }
    public List<OrderEntry>? Entries { get; set; }
    public DateTime Date { get; set; }
    public string? Status { get; set; }
}