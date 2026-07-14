using InterviewReview.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InterviewReview.Domain.Data;

// ISSUE: DbContext (a persistence/infrastructure concern) lives in the Domain layer,
// so the domain depends on EF Core. This inverts the intended dependency direction
// and makes the domain untestable without a database provider.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Customer> Customers => Set<Customer>();

    // ISSUE: Seed data includes hardcoded credentials and PII (credit card numbers)
    // committed to source control.
    public void Seed()
    {
        if (Users.Any()) return;

        var admin = new User
        {
            Username = "admin",
            Email = "admin@example.com",
            Role = "admin",
            IsAdmin = true,
            CreatedAt = DateTime.UtcNow
        };
        admin.SetPassword("Password123!"); // ISSUE: hardcoded default admin password

        var user = new User
        {
            Username = "jbloggs",
            Email = "joe@example.com",
            Role = "user",
            CreatedAt = DateTime.UtcNow
        };
        user.SetPassword("letmein");

        Users.AddRange(admin, user);

        Customers.Add(new Customer
        {
            Name = "Acme Ltd",
            Email = "buyer@acme.example",
            CreditCardNumber = "4111111111111111",
            Address = "1 Test Street",
            IsVip = true
        });

        Products.AddRange(
            new Product { Name = "Widget", Price = 9.99, Stock = 100, Category = "Hardware" },
            new Product { Name = "Gadget", Price = 19.99, Stock = 5, Category = "Hardware" },
            new Product { Name = "Sprocket", Price = 4.5, Stock = 0, Category = "Spares", Discontinued = true }
        );

        SaveChanges();
    }
}
