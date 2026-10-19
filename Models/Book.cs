public class Book
{
    // משתנה סטטי ששומר את המספר הרץ ומתחיל ב-1
    
    private static int _counter = 1;
    public int Id { get; } = _counter++;
    public string Title { get; set; }
    public string Author { get; set; }

}