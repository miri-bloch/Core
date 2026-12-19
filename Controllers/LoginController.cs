using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Book.Models;
using Book.Services;

namespace Book.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    // POST /api/login
    // מקבל { username, password } ומחזיר את ה-JWT כמחרוזת
    [HttpPost]
    public ActionResult<string> Login([FromBody] User user)
    {
        var dt = DateTime.Now;
        var expectedPassword = $"t{dt.Year}#{dt.Day}!";

        if (user.Username != "admin" || user.Password != expectedPassword)
        {
            return Unauthorized("Invalid username or password");
        }

        var claims = new List<Claim>
        {
            new Claim("Id", "123456"),
        };

        var token = TokenService.GetToken(claims);
        return new OkObjectResult(TokenService.WriteToken(token));
    }
}
