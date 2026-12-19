namespace Book.Models;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // פרטי התחברות — לא מוחזרים ללקוח (ראה את UsersController.GetAll)
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
