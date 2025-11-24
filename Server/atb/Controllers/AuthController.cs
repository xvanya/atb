using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using atb.Data;
using atb.Models;

namespace atb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // реєстрація тута =>
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register([FromBody] User dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                return BadRequest("Username already exists");

            _context.Users.Add(dto);
            await _context.SaveChangesAsync();

            return Ok(dto);
        }
        [HttpPost("login")]
        public async Task<ActionResult<User>> Login([FromBody] User dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username && u.PasswordHash == dto.PasswordHash);
            if (user == null) return Unauthorized();
            return Ok(user);
        }
    }
}
