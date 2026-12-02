using Microsoft.Data.Sqlite;

namespace BookLibraryApp;

public sealed class BookRepository
{
    private readonly LibraryDatabase _db;

    public BookRepository(LibraryDatabase db)
    {
        _db = db;
    }

    public int AddBook(string title, string author, int year, double price)
    {
        const string sql = """
            INSERT INTO Books (Title, Author, Year, Price)
            VALUES (@Title, @Author, @Year, @Price);
            SELECT last_insert_rowid();
            """;

        var parameters = new[]
        {
            new SqliteParameter("@Title", title),
            new SqliteParameter("@Author", string.IsNullOrWhiteSpace(author) ? DBNull.Value : author),
            new SqliteParameter("@Year", year),
            new SqliteParameter("@Price", price)
        };

        object? scalar = _db.ExecuteScalar(sql, parameters);
        if (scalar is null)
        {
            return -1;
        }

        int newId = Convert.ToInt32(scalar);
        Console.WriteLine($"Добавлена книга [ID={newId}]: «{title}» ({author}, {year}) — {price:F2}");
        return newId;
    }

    public void ShowAllBooks()
    {
        const string sql = "SELECT Id, Title, Author, Year, Price FROM Books ORDER BY Id;";
        var books = _db.ExecuteReader(sql, MapBook);
        PrintTable(books);
    }

    public void FindByAuthor(string author)
    {
        const string sql = """
            SELECT Id, Title, Author, Year, Price
            FROM Books
            WHERE Author LIKE @Author
            ORDER BY Id;
            """;

        var parameters = new[]
        {
            new SqliteParameter("@Author", $"%{author}%")
        };

        var books = _db.ExecuteReader(sql, MapBook, parameters);
        PrintTable(books);
    }

    public void UpdatePrice(int id, double newPrice)
    {
        const string sql = "UPDATE Books SET Price = @Price WHERE Id = @Id;";
        var parameters = new[]
        {
            new SqliteParameter("@Price", newPrice),
            new SqliteParameter("@Id", id)
        };

        int rows = _db.ExecuteNonQuery(sql, parameters);
        Console.WriteLine(rows > 0
            ? $"Цена книги [ID={id}] изменена на {newPrice:F2}."
            : $"Книга [ID={id}] не найдена.");
    }

    public void DeleteBook(int id)
    {
        const string sql = "DELETE FROM Books WHERE Id = @Id;";
        var parameters = new[]
        {
            new SqliteParameter("@Id", id)
        };

        int rows = _db.ExecuteNonQuery(sql, parameters);
        Console.WriteLine(rows > 0
            ? $"Книга [ID={id}] удалена."
            : $"Книга [ID={id}] не найдена.");
    }

    public void ShowBooksByPriceRange(double minPrice, double maxPrice)
    {
        if (minPrice > maxPrice)
        {
            (minPrice, maxPrice) = (maxPrice, minPrice);
        }

        const string sql = """
            SELECT Id, Title, Author, Year, Price
            FROM Books
            WHERE Price BETWEEN @MinPrice AND @MaxPrice
            ORDER BY Price ASC, Id ASC;
            """;

        var parameters = new[]
        {
            new SqliteParameter("@MinPrice", minPrice),
            new SqliteParameter("@MaxPrice", maxPrice)
        };

        var books = _db.ExecuteReader(sql, MapBook, parameters);
        Console.WriteLine($"Книги с ценой от {minPrice:F2} до {maxPrice:F2}:");
        PrintTable(books);
    }

    public void ShowBooksSortedByYear(bool ascending = true)
    {
        string sql = ascending
            ? "SELECT Id, Title, Author, Year, Price FROM Books ORDER BY Year ASC, Id ASC;"
            : "SELECT Id, Title, Author, Year, Price FROM Books ORDER BY Year DESC, Id ASC;";

        var books = _db.ExecuteReader(sql, MapBook);
        Console.WriteLine(ascending ? "Сортировка по году (по возрастанию):" : "Сортировка по году (по убыванию):");
        PrintTable(books);
    }

    private static Book MapBook(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Title = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
        Author = reader.IsDBNull(2) ? "—" : reader.GetString(2),
        Year = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
        Price = reader.IsDBNull(4) ? 0.0 : reader.GetDouble(4)
    };

    private static void PrintTable(List<Book> books)
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Записи не найдены.");
            return;
        }

        Console.WriteLine($"{"ID",-4} | {"Название",-32} | {"Автор",-22} | {"Год",-6} | {"Цена",10}");
        Console.WriteLine(new string('-', 84));

        foreach (var book in books)
        {
            string author = book.Author ?? "—";
            Console.WriteLine($"{book.Id,-4} | {Truncate(book.Title, 32),-32} | {Truncate(author, 22),-22} | {book.Year,-6} | {book.Price,10:F2}");
        }
    }

    private static string Truncate(string value, int maxLength)
    {
        if (value.Length <= maxLength)
        {
            return value;
        }

        return maxLength > 1 ? value[..(maxLength - 1)] + "…" : value[..maxLength];
    }
}