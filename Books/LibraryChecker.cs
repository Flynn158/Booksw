namespace BookLibraryApp;

public sealed class LibraryChecker
{
    private readonly BookRepository _repository;

    public LibraryChecker(BookRepository repository)
    {
        _repository = repository;
    }
    public void Run()
    {
        int id1 = _repository.AddBook("CLR via C#", "Jeffrey Richter", 2012, 1450.00);
        int id2 = _repository.AddBook("Clean Code", "Robert C. Martin", 2008, 1120.50);
        _ = _repository.AddBook("Refactoring", "Martin Fowler", 2018, 1300.00);

        Console.WriteLine("\nСписок после добавления");
        _repository.ShowAllBooks();

        if (id2 > 0)
        {
            _repository.UpdatePrice(id2, 950.00);
        }

        if (id1 > 0)
        {
            _repository.DeleteBook(id1);
        }

        Console.WriteLine("\nСписок после изменений");
        _repository.ShowAllBooks();
    }
}