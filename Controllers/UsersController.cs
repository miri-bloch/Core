using System.Collections.Generic;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserModel = Book.Models.User;

namespace core.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public UsersController(IWebHostEnvironment env)
    {
        _env = env;
    }

    // שולף את כל המשתמשים מתוך Data/user.json
    // כתובת ה-URL: GET /api/users  (דורש JWT תקין, אחרת 401)
    [Authorize]
    [HttpGet]
    public ActionResult<IEnumerable<object>> GetAll()
    {
        var path = Path.Combine(_env.ContentRootPath, "Data", "user.json");

        if (!System.IO.File.Exists(path))
            return NotFound();

        var json = System.IO.File.ReadAllText(path);

        var users = JsonSerializer.Deserialize<List<UserModel>>(json) ?? [];

        // מחזירים רק שדות תצוגה — לעולם לא את הסיסמה
        var result = users.Select(u => new { u.Id, u.Name, u.Email });

        return Ok(result);
    }
}
