using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InterviewReview.Domain.Entities;

// ISSUE: Domain entity is polluted with EF/persistence concerns (Table/Column attributes),
// coupling the domain model to the database schema.
[Table("Users")]
public class User
{
    [Key]
    public int Id { get; set; }

    [Column("user_name")]
    public string Username { get; set; } = "";

    // ISSUE: Plaintext password persisted alongside a weak hash. Sensitive data on the entity.
    public string Password { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public string Email { get; set; } = "";

    // ISSUE: Role stored as a magic string; no enum, no validation.
    public string Role { get; set; } = "user";

    public bool IsAdmin { get; set; }

    public int FailedLoginAttempts { get; set; }

    public DateTime CreatedAt { get; set; }

    // ISSUE: Business/security logic living on an anemic-ish entity using MD5 (broken hash).
    public void SetPassword(string password)
    {
        Password = password; // ISSUE: keeps plaintext
        using var md5 = System.Security.Cryptography.MD5.Create();
        var bytes = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        PasswordHash = Convert.ToHexString(bytes);
    }

    // ISSUE: no timing-safe comparison, relies on broken MD5.
    public bool CheckPassword(string password)
    {
        using var md5 = System.Security.Cryptography.MD5.Create();
        var bytes = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes) == PasswordHash;
    }
}
