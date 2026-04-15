using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Data;
using MyFirstApi.Models;
using System.Xml.Linq;
using MyFirstApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users.ToListAsync();
        return Ok(users);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] CreateUserDTO dto)
    {       
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == dto.Name);

        if (user == null)
        {
            return NotFound($"User {dto.Name} not found!");
        }
        
        if (user.Password != dto.Password)
        {
            return Unauthorized("Incorrect password!");
        }
        return Ok($"Succesfully logged in as {user.Name}");
    }

    [HttpPost("registration")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDTO dto)
    {
        if(await _context.Users.AnyAsync(u => u.Name == dto.Name))
        {
            return Conflict($"User {dto.Name} already exists!");
        }

        var newUser = new User
        {
            Name = dto.Name,
            Password = dto.Password
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();
        return Created("", $"User {newUser.Name} has been successfully created!");
    }

    [HttpDelete("clear-users")]
    public async Task<IActionResult> ClearUsers()
    {
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM Users");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM sqlite_sequence WHERE name='Users'");
        return Ok("Users table has been cleared!");
    }
}