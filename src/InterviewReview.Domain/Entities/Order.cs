namespace InterviewReview.Domain.Entities;

// ISSUE: God-ish entity mixing data, status as magic strings, and mutable line items
// with no encapsulation. Public setters everywhere; no invariants enforced.
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public List<OrderItem> Items { get; set; } = new();

    // ISSUE: status is a magic string; valid values not enforced anywhere.
    public string Status { get; set; } = "New";

    public double Total { get; set; }
    public double Discount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Notes { get; set; }
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public double UnitPrice { get; set; }
    public int Quantity { get; set; }
}
