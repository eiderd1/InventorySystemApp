using Microsoft.AspNetCore.Mvc;
using Inventory.API.Data;
using Inventory.API.DTOs;
using Inventory.API.Models;
using Inventory.API.Services;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase {
    private readonly ApplicationDbContext _db;
    private readonly IAuthService _auth;
    public AuthController(ApplicationDbContext db, IAuthService auth){ _db = db; _auth = auth; }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req){
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if(user == null) return Unauthorized();
        if(!_auth.VerifyPassword(req.Password, user.PasswordHash)) return Unauthorized();
        var token = _auth.GenerateJwtToken(user);
        return Ok(new LoginResponse { AccessToken = token, Username = user.Username });
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] LoginRequest req){
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if(user == null) return NotFound();
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);
        await _db.SaveChangesAsync();
        return Ok();
    }
}
