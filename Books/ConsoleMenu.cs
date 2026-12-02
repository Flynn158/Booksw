using System.Globalization;

namespace BookLibraryApp;

public sealed class ConsoleMenu
{
    private readonly BookRepository _repository;
    private readonly LibraryChecker _checker;

    public ConsoleMenu(BookRepository repository, LibraryChecker checker)
    {
        _repository = repository;
        _checker = checker;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== БИБЛИОТЕКА КНИГ ===");
            Console.WriteLine("1. Добавить книгу");
            Console.WriteLine("2. Показать все книги");
            Console.WriteLine("3. Найти по автору");
            Console.WriteLine("4. Изменить цену книги");
            Console.WriteLine("5. Удалить книгу");
            Console.WriteLine("6. [Бонус] Отчёт по диапазону цен");
            Console.WriteLine("7. [Бонус] Сортировка по году");
            Console.WriteLine("8. Автопроверка (Этап 3)");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            if (choice == "0")
            {
                break;
            }

            switch (choice)
            {
                case "1":
                    AddBook();
                    break;
                case "2":
                    _repository.ShowAllBooks();
                    break;
                case "3":
                    Console.Write("Автор: ");
                    _repository.FindByAuthor(Console.ReadLine() ?? string.Empty);
                    break;
                case "4":
                    UpdatePrice();
                    break;
                case "5":
                    DeleteBook();
                    break;
                case "6":
                    ShowPriceRange();
                    break;
                case "7":
                    Console.Write("По возрастанию? (y/n): ");
                    bool asc = (Console.ReadLine()?.Trim().ToLowerInvariant() ?? "y") != "n";
                    _repository.ShowBooksSortedByYear(asc);
                    break;
                case "8":
                    _checker.Run();
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    private void AddBook()
    {
        Console.Write("Название: ");
        string title = (Console.ReadLine() ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Название обязательно.");
            return;
        }

        Console.Write("Автор: ");
        string author = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Год: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Console.WriteLine("Некорректный год.");
            return;
        }

        Console.Write("Цена: ");
        if (!TryParseDouble(Console.ReadLine(), out double price))
        {
            Console.WriteLine("Некорректная цена.");
            return;
        }

        _repository.AddBook(title, author, year, price);
    }

    private void UpdatePrice()
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Некорректный ID.");
            return;
        }

        Console.Write("Новая цена: ");
        if (!TryParseDouble(Console.ReadLine(), out double newPrice))
        {
            Console.WriteLine("Некорректная цена.");
            return;
        }

        _repository.UpdatePrice(id, newPrice);
    }

    private void DeleteBook()
    {
        Console.Write("ID книги: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Некорректный ID.");
            return;
        }

        _repository.DeleteBook(id);
    }

    private void ShowPriceRange()
    {
        Console.Write("Мин. цена: ");
        if (!TryParseDouble(Console.ReadLine(), out double minPrice))
        {
            Console.WriteLine("Некорректная минимальная цена.");
            return;
        }

        Console.Write("Макс. цена: ");
        if (!TryParseDouble(Console.ReadLine(), out double maxPrice))
        {
            Console.WriteLine("Некорректная максимальная цена.");
            return;
        }

        _repository.ShowBooksByPriceRange(minPrice, maxPrice);
    }

    private static bool TryParseDouble(string? input, out double value)
    {
        string normalized = (input ?? string.Empty).Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
    }
}