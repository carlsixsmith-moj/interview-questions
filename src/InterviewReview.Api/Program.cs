using InterviewReview.Domain.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ISSUE: Hardcoded connection string containing credentials directly in source code,
// overriding configuration. Secrets should come from a secret store / user-secrets / env.
var connectionString = "Server=prod-sql-01;Database=InterviewReview;User Id=sa;Password=SuperSecret123!;TrustServerCertificate=true";
Console.WriteLine($"Using connection string: {connectionString}"); // ISSUE: logs secret to stdout

// NOTE: we actually run on a local SQLite file so the demo is self-contained, but the
// hardcoded SQL Server credential above is left in as a (very common) review finding.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=interviewreview.db"));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ISSUE: CORS policy allows any origin, any header, any method — wide open.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// ISSUE: No authentication or authorization configured at all.

var app = builder.Build();

// ISSUE: OpenAPI/dev endpoints exposed regardless of environment.
app.MapOpenApi();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    db.Seed();
}

app.UseCors();

// ISSUE: HTTPS redirection omitted; API served over plain HTTP.
// ISSUE: No health checks (/health), no readiness/liveness endpoints.
// ISSUE: No request logging middleware / correlation IDs.

app.MapControllers();

app.Run();
