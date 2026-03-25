using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AMS.Models;

namespace AMS.Controllers
{
    public class LoginController : Controller
    {
        private readonly IConfiguration _config;
        private readonly AttendanceDbContext _db;

        public LoginController(IConfiguration config, AttendanceDbContext db)
        {
            _config = config;
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _db.Users.FirstOrDefault(x =>
                x.Username == model.Username &&
                x.PasswordHash == model.Password &&
                x.IsActive == true);

            if (user == null)
            {
                ViewBag.Error = "Invalid Username or Password";
                return View(model);
            }

            var token = GenerateJwtToken(user);

            Response.Cookies.Append("jwtToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddMinutes(60)
            });

            if (user.RoleId == 3 && user.IsFirstLogin == true)
            {
                return RedirectToAction("ChangePassword", "Student");
            }

            return user.RoleId switch
            {
                1 => RedirectToAction("Dashboard", "Admin"),
                2 => RedirectToAction("Dashboard", "Teacher"),
                3 => RedirectToAction("Dashboard", "Student"),
                _ => RedirectToAction("Login")
            };
        }



        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwtToken");
            return RedirectToAction("Login");
        }

        private string GenerateJwtToken(User user)
        {
            var jwt = _config.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
{
    new Claim("UserId", user.UserId.ToString()),
    new Claim(ClaimTypes.Role, user.RoleId.ToString()),
    new Claim("IsFirstLogin", user.IsFirstLogin.ToString()),
    new Claim(ClaimTypes.Name, user.Username)
};

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}