using System.Collections.Generic;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public static class BookService
    {
        public static List<Book> GetBooks()
        {
            return new List<Book>
            {
                new Book
                {
                    Title = "Тени прошлого",
                    Author = "Анна Власова",
                    Genre = "Фэнтези",
                    Rating = 4.8,
                    Description = "История о магии и древних тайнах.",
                    Cover = "https://picsum.photos/200/300?1"
                },

                new Book
                {
                    Title = "Код пустоты",
                    Author = "Илья Морозов",
                    Genre = "Sci-Fi",
                    Rating = 4.5,
                    Description = "Научная фантастика про ИИ.",
                    Cover = "https://picsum.photos/200/300?2"
                },

                new Book
                {
                    Title = "Последний шанс",
                    Author = "Мария Орлова",
                    Genre = "Драма",
                    Rating = 4.2,
                    Description = "Тяжёлая история выбора.",
                    Cover = "https://picsum.photos/200/300?3"
                },

                new Book
                {
                    Title = "Чёрное солнце",
                    Author = "Егор Климов",
                    Genre = "Ужасы",
                    Rating = 4.9,
                    Description = "Мистический хоррор.",
                    Cover = "https://picsum.photos/200/300?4"
                }
            };
        }
    }
}