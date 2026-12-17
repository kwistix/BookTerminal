using BookTerminal.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookTerminal.Api.Controllers
{
    /// <summary>
    /// Контроллер для авторизации пользователей в системе.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BookTerminalDbContext _context;

        public AuthController(BookTerminalDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Проверяет логин и пароль пользователя.
        /// </summary>
        /// <param name="request">Данные для входа (логин и пароль).</param>
        /// <returns>Данные пользователя и его роль или ошибку 401.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login == request.Login && u.Password == request.Password);

            if (user == null)
                return Unauthorized("Неверный логин или пароль.");

            return Ok(new
            {
                user.UserId,
                user.FullName,
                RoleName = user.Role?.RoleName ?? string.Empty
            });
        }
    }

    /// <summary>
    /// Модель запроса на авторизацию.
    /// </summary>
    public class LoginRequest
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
