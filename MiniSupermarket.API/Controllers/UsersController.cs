using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/users
    [ApiController]
    public class UsersController : ControllerBase
    {
        private static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };
        private readonly SupermarketDbContext _db;

        public UsersController(SupermarketDbContext db)
        {
            _db = db;
        }

        // GET /api/users: danh sách tài khoản (không trả mật khẩu)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _db.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new { Id = u.UserId, u.Username, u.FullName, u.Role, u.IsActive })
                .ToListAsync();
            return Ok(users);
        }

        // POST /api/users: thêm tài khoản mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest(new { message = "Thiếu tên đăng nhập hoặc mật khẩu." });

            var role = ValidRoles.FirstOrDefault(r => r.Equals(req.Role, StringComparison.OrdinalIgnoreCase));
            if (role == null)
                return BadRequest(new { message = "Vai trò phải là Admin, Cashier hoặc Warehouse." });

            if (await _db.Users.AnyAsync(u => u.Username == req.Username))
                return Conflict(new { message = "Tên đăng nhập đã tồn tại." });

            var user = new User
            {
                Username = req.Username.Trim(),
                Password = BCrypt.Net.BCrypt.HashPassword(req.Password),
                FullName = string.IsNullOrWhiteSpace(req.FullName) ? req.Username.Trim() : req.FullName.Trim(),
                Role = role,
                IsActive = true
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok(new { Id = user.UserId, user.Username, user.FullName, user.Role, user.IsActive });
        }

        // PUT /api/users/{id}/reset-password
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest req)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản." });
            if (string.IsNullOrWhiteSpace(req.NewPassword))
                return BadRequest(new { message = "Mật khẩu mới không được để trống." });

            user.Password = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }

        // PUT /api/users/{id}/toggle-lock: khóa / mở khóa
        [HttpPut("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id, [FromBody] ToggleLockRequest req)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản." });

            user.IsActive = req.IsActive;
            await _db.SaveChangesAsync();
            return Ok(new { success = true, user.IsActive });
        }
    }

    public class CreateUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ToggleLockRequest
    {
        public bool IsActive { get; set; }
    }
}