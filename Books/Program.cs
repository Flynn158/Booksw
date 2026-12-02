using System.Text;
using BookLibraryApp;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var database = new LibraryDatabase("library.db");
database.InitializeBooksTable();

var repository = new BookRepository(database);
var checker = new LibraryChecker(repository);
var menu = new ConsoleMenu(repository, checker);

menu.Run();