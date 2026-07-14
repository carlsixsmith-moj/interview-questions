namespace InterviewReview.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";

    // ISSUE: PII stored in plain fields with no protection/encryption, mutable everywhere.
    public string CreditCardNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public bool IsVip { get; set; }
}
