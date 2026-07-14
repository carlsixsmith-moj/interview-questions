namespace InterviewReview.Domain.Entities;

// ISSUE: Fully anemic model — no invariants, everything public-settable, negative
// stock/price are representable. No value objects (e.g. Money).
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";

    // ISSUE: price as double (floating point money), publicly settable, no currency.
    public double Price { get; set; }

    public int Stock { get; set; }
    public string Category { get; set; } = "";
    public bool Discontinued { get; set; }
}
