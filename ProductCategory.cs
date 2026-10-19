namespace lesson_1;

public class ProductCategory
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public List<string> Products { get; set; } = [];
}