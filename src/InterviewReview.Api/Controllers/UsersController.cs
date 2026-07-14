using InterviewReview.Domain.Data;
using InterviewReview.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterviewReview.Api.Controllers;

// ISSUE: No [Authorize] anywhere — anonymous access to user data and admin operations.
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    // ISSUE: Returns full User entities including Password, PasswordHash and Email.
    // No DTO / projection; over-posting and sensitive data exposure.
    [HttpGet]
    public IEnumerable<User> GetAll()
    {
        return _db.Users.ToList();
    }

    // ISSUE: Classic SQL injection — user input concatenated straight into raw SQL.
    [HttpGet("search")]
    public IActionResult Search(string username)
    {
        var sql = "SELECT * FROM Users WHERE user_name = '" + username + "'";
        Console.WriteLine("Executing: " + sql); // ISSUE: logs raw query
        var users = _db.Users.FromSqlRaw(sql).ToList();
        return Ok(users);
    }

    // ISSUE: Login endpoint returns whether the user exists (user enumeration), logs the
    // plaintext password, and has no rate limiting / lockout enforcement.
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        Console.WriteLine($"Login attempt user={request.Username} password={request.Password}"); // ISSUE

        var user = _db.Users.FirstOrDefault(u => u.Username == request.Username);
        if (user == null)
        {
            return NotFound("No such user"); // ISSUE: user enumeration
        }

        if (user.CheckPassword(request.Password))
        {
            // ISSUE: no token/session issued; returns the whole user incl. secrets.
            return Ok(user);
        }

        return Unauthorized("Bad password");
    }

    // ISSUE: Creating a user stores the plaintext password and trusts client-supplied
    // IsAdmin/Role (privilege escalation via mass assignment).
    [HttpPost]
    public IActionResult Create([FromBody] User user)
    {
        try
        {
            user.SetPassword(user.Password);
            _db.Users.Add(user);
            _db.SaveChanges();
            return Ok(user);
        }
        catch
        {
            // ISSUE: exception swallowed silently; caller gets a misleading success-ish 400.
            return BadRequest();
        }
    }

    // ISSUE: Destructive admin operation with no authorization and no confirmation.
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = _db.Users.Find(id);
        if (user != null)
        {
            _db.Users.Remove(user);
            _db.SaveChanges();
        }
        return Ok();
    }
}

// ISSUE: request model in the same file as the controller; no validation attributes.
public class LoginRequest
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
