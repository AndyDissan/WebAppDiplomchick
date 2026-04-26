using Microsoft.AspNetCore.Mvc;
using WebAppDiplomchick.Data;
using WebAppDiplomchick.DTOs;
using WebAppDiplomchick.Models;
using WebAppDiplomchick.Services;

namespace WebAppDiplomchick.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwt;
        private readonly IEventLogService _eventLog;

        public AuthController(AppDbContext context, JwtService jwt, IEventLogService eventLog)
        {
            _context = context;
            _jwt = jwt;
            _eventLog = eventLog;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Login and password are required." });

            if (dto.Password != dto.ConfirmPassword)
                return BadRequest(new { message = "Passwords do not match." });

            var exists = _context.Users.Any(x => x.Login == dto.Login);
            if (exists)
                return BadRequest(new { message = "User with this login already exists." });

            var user = new User
            {
                Login = dto.Login.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Viewer"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await _eventLog.LogAsync(
                HttpContext,
                "Register",
                "User",
                user.Id.ToString(),
                $"User {user.Login} registered. FullName={dto.FullName ?? "-"}, Email={dto.Email ?? "-"}");

            return Ok(new { message = "User created" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Login == dto.Login);

            if (user == null)
                return Unauthorized();

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized();

            var token = _jwt.GenerateToken(user);
            await _eventLog.LogAsync(HttpContext, "Login", "User", user.Id.ToString(), $"User {user.Login} logged in");

            return Ok(new { token });
        }
    }
}