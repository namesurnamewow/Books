using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManagerApp
{
    public class Book
    {
        // Уникальный идентификатор книги (Guid)
        public Guid Id { get; set; }

        // Название книги (обязательное поле)
        public string Title { get; set; }

        // Автор книги (обязательное поле)
        public string Author { get; set; }

        // Год издания книги
        public int Year { get; set; }

        // Конструктор по умолчанию
        public Book()
        {
            Id = Guid.NewGuid(); // Автоматически генерируем новый Guid
        }

        // Конструктор с параметрами для удобного создания книги
        public Book(string title, string author, int year)
        {
            Id = Guid.NewGuid(); // Генерируем уникальный ID
            Title = title;       // Устанавливаем название
            Author = author;     // Устанавливаем автора
            Year = year;         // Устанавливаем год
        }
    }
}

