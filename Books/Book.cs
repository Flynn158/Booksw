namespace BookLibraryApp;

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public int Year { get; set; }
    public double Price { get; set; }
}