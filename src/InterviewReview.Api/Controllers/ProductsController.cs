using InterviewReview.Domain.Data;
using InterviewReview.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InterviewReview.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // ISSUE: hardcoded "API key" checked against a constant; ineffective and secret in source.
    private const string ApiKey = "12345-SECRET-KEY";

    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IEnumerable<Product> GetAll() => _db.Products.ToList();

    // ISSUE: "auth" via query-string API key compared with ==; also leaks via URL/logs.
    [HttpPost]
    public IActionResult Create([FromQuery] string apiKey, [FromBody] Product product)
    {
        if (apiKey != ApiKey)
        {
            return Unauthorized();
        }

        // ISSUE: no validation — negative price/stock accepted.
        _db.Products.Add(product);
        _db.SaveChanges();
        return Ok(product);
    }

    // ISSUE: applies a price change with duplicated magic-number discount logic that also
    // exists in OrderProcessor; no concurrency handling.
    [HttpPost("{id}/discount")]
    public IActionResult ApplyDiscount(int id, [FromQuery] int percent)
    {
        var product = _db.Products.Find(id);
        if (product == null) return NotFound();

        if (percent > 90) percent = 90; // magic number
        product.Price = product.Price - (product.Price * percent / 100.0);
        _db.SaveChanges();
        return Ok(product);
    }
}
