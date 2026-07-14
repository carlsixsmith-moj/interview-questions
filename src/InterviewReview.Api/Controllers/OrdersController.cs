using InterviewReview.Domain.Data;
using InterviewReview.Domain.Entities;
using InterviewReview.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterviewReview.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        // ISSUE: N+1 / loads everything with no paging; includes customer PII.
        var orders = _db.Orders.Include(o => o.Items).Include(o => o.Customer).ToList();
        return Ok(orders);
    }

    // ISSUE: Business logic and persistence concerns mixed directly in the controller;
    // instantiates domain service with `new` (no DI), no validation of the DTO.
    [HttpPost]
    public IActionResult Create([FromBody] Order order)
    {
        var processor = new OrderProcessor();
        var result = processor.ProcessOrder(order);

        // ISSUE: relies on magic string return codes from the processor.
        if (result != "OK")
        {
            return BadRequest(result);
        }

        _db.Orders.Add(order);
        _db.SaveChanges();
        return Ok(order);
    }

    // ISSUE: async-over-sync — blocks a thread with .Result on an async call.
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var order = _db.Orders.FindAsync(id).AsTask().Result;
        if (order == null) return NotFound();
        return Ok(order);
    }
}
