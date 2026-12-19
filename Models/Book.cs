namespace Book.Models;

public class Book
{
    // מונה סטטי שמייצר מזהים עוקבים לספרים שנוספים בזמן ריצה
    private static int _counter = 1;

    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;


    public static int NextId() => _counter++;

    public static void EnsureNextIdAbove(int id)
    {
        if (id >= _counter)
            _counter = id + 1;
    }
}
