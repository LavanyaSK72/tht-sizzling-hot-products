namespace SizzlingHotProductsMVC.Models;

//Represents a sale or cancellation event (+1 or -1)
public record ProductSale(
    DateTime Date,
    string CustomerId,
    string ProductId,
    int Delta
);