using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.Helpers;
using NotesApi.Models;
using System.Security.Cryptography;
using System.Text;

namespace NotesApi.Controllers
{
    [ApiController]
    [Route("")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                return BadRequest("Email already exists.");

            using var sha = SHA256.Create();
            var hashedPassword = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(user.PasswordHash)));
            user.PasswordHash = hashedPassword;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User user)
        {
            using var sha = SHA256.Create();
            var hashedPassword = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(user.PasswordHash)));

            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email && u.PasswordHash == hashedPassword);
            if (dbUser == null) return Unauthorized();

            var token = JwtHelper.GenerateToken(dbUser);
            return Ok(token);
        }
    }
}
