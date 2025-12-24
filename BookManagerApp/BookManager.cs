using System;
using Npgsql;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManagerApp
{
    public class BookManager
    {
        // Строка подключения - настройте под свою БД
        private string connectionString = "Host=localhost;Username=postgres;Password=789456;Database=Books";

        public void AddBook(Book book)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Books (Id, Title, Author, Year) VALUES (@id, @title, @author, @year)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", book.Id);
                    cmd.Parameters.AddWithValue("title", book.Title);
                    cmd.Parameters.AddWithValue("author", book.Author);
                    cmd.Parameters.AddWithValue("year", book.Year);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool RemoveBook(Guid bookId)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Books WHERE Id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", bookId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Book> FindBookByName(string title)
        {
            var books = new List<Book>();

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Books WHERE Title ILIKE @title ORDER BY Title";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("title", $"%{title}%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            books.Add(new Book
                            {
                                Id = reader.GetGuid(0),
                                Title = reader.GetString(1),
                                Author = reader.GetString(2),
                                Year = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }

            return books;
        }

        public List<Book> FindBookByAuthor(string author)
        {
            var books = new List<Book>();

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Books WHERE Author ILIKE @author ORDER BY Title";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("author", $"%{author}%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            books.Add(new Book
                            {
                                Id = reader.GetGuid(0),
                                Title = reader.GetString(1),
                                Author = reader.GetString(2),
                                Year = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }

            return books;
        }

        public List<Book> GetAllBooks()
        {
            var books = new List<Book>();

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Books ORDER BY Title";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            books.Add(new Book
                            {
                                Id = reader.GetGuid(0),
                                Title = reader.GetString(1),
                                Author = reader.GetString(2),
                                Year = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }

            return books;
        }
    }
}

