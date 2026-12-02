using System.Data;
using Microsoft.Data.Sqlite;

namespace BookLibraryApp;

public sealed class LibraryDatabase
{
    public string ConnectionString { get; }

    public LibraryDatabase(string dbFilePath = "library.db")
    {
        ConnectionString = $"Data Source={dbFilePath}";
    }

    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public static void CloseConnection(SqliteConnection? connection)
    {
        if (connection is not null && connection.State != ConnectionState.Closed)
        {
            connection.Close();
        }
    }

    public void InitializeBooksTable()
    {
        SqliteConnection? connection = null;
        try
        {
            connection = OpenConnection();

            const string sql = """
                CREATE TABLE IF NOT EXISTS Books (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Author TEXT,
                    Year INTEGER,
                    Price REAL
                );
                """;

            using var command = new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();
            Console.WriteLine("Таблица Books готова (Id — PRIMARY KEY AUTOINCREMENT).");
        }
        catch (SqliteException ex)
        {
            Console.WriteLine($"Ошибка SQLite при создании таблицы: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при создании таблицы: {ex.Message}");
        }
        finally
        {
            CloseConnection(connection);
        }
    }

    public int ExecuteNonQuery(string sql, IEnumerable<SqliteParameter>? parameters = null)
    {
        SqliteConnection? connection = null;
        try
        {
            connection = OpenConnection();
            using var command = new SqliteCommand(sql, connection);
            AddParameters(command, parameters);
            return command.ExecuteNonQuery();
        }
        catch (SqliteException ex)
        {
            Console.WriteLine($"Ошибка SQLite при выполнении команды: {ex.Message}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при выполнении команды: {ex.Message}");
            return 0;
        }
        finally
        {
            CloseConnection(connection);
        }
    }

    public object? ExecuteScalar(string sql, IEnumerable<SqliteParameter>? parameters = null)
    {
        SqliteConnection? connection = null;
        try
        {
            connection = OpenConnection();
            using var command = new SqliteCommand(sql, connection);
            AddParameters(command, parameters);
            return command.ExecuteScalar();
        }
        catch (SqliteException ex)
        {
            Console.WriteLine($"Ошибка SQLite при получении значения: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении значения: {ex.Message}");
            return null;
        }
        finally
        {
            CloseConnection(connection);
        }
    }

    public List<T> ExecuteReader<T>(
        string sql,
        Func<SqliteDataReader, T> mapRow,
        IEnumerable<SqliteParameter>? parameters = null)
    {
        var items = new List<T>();
        SqliteConnection? connection = null;

        try
        {
            connection = OpenConnection();
            using var command = new SqliteCommand(sql, connection);
            AddParameters(command, parameters);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(mapRow(reader));
            }
        }
        catch (SqliteException ex)
        {
            Console.WriteLine($"Ошибка SQLite при чтении данных: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при чтении данных: {ex.Message}");
        }
        finally
        {
            CloseConnection(connection);
        }

        return items;
    }

    private static void AddParameters(SqliteCommand command, IEnumerable<SqliteParameter>? parameters)
    {
        if (parameters is null)
        {
            return;
        }

        foreach (var parameter in parameters)
        {
            command.Parameters.Add(parameter);
        }
    }
}