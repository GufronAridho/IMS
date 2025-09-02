using Microsoft.AspNetCore.Mvc;
using IMS.Data;
using IMS.Models;
using IMS.Service;
using Microsoft.EntityFrameworkCore;

namespace IMS.Controllers
{
    [Route("[controller]")]
    public class LoginController : Controller 
    {
        private readonly AppDbContext dbContext;
        private readonly IPasswordService passwordService;

        public LoginController(AppDbContext dbContext, IPasswordService passwordService)
        {
            this.dbContext = dbContext;
            this.passwordService = passwordService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost("LoginAttempt")]
        public async Task<IActionResult> LoginAttempt([FromBody] LoginInput input)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = ModelState.Values.SelectMany(v => v.Errors)
                                             .Select(e => e.ErrorMessage)
                });
            }

            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Username == input.Username);

            if (user == null || !passwordService.VerifyPassword(input.Password, user.PasswordHash))
            {
                return Unauthorized(new { success = false, message = "Invalid username or password" });
            }

            // Store session
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Role", user.Role);

            return Ok(new
            {
                success = true,
                message = "Login successful",
                data = new
                {
                    username = user.Username,
                    email = user.Email,
                    role = user.Role
                }
            });
        }

        public IActionResult Register()
        {
            return View();
        }



    }
}

