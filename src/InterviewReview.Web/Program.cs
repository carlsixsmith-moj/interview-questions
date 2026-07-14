using InterviewReview.Web.Components;
using InterviewReview.Domain.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ISSUE: The Blazor front-end talks directly to the database via EF Core, bypassing the
// API entirely. Two apps now own the same schema. AddDbContext is scoped but Blazor
// Server components are long-lived, which invites captive-dependency / concurrency bugs.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=interviewreview.db"));

// ISSUE: HttpClient registered with a hardcoded base address and no resilience/handlers.
builder.Services.AddHttpClient();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    db.Seed();
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
