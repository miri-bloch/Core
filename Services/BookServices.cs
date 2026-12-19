using Book.Interfaces;
using BookModel = Book.Models.Book;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Book.Services
{
    public class BookServices : IBookServices
    {
        // הרשימה נטענת מקובץ ה-JSON (Data/books.json) בזמן יצירת השירות
        private readonly List<BookModel> _books;

        public BookServices(IWebHostEnvironment env)
        {
            var path = Path.Combine(env.ContentRootPath, "Data", "books.json");

            var json = File.Exists(path) ? File.ReadAllText(path) : "[]";

            _books = JsonSerializer.Deserialize<List<BookModel>>(json) ?? [];

            // מונה המזהים ממשיך מהמזהה הגבוה ביותר שקיים בקובץ
            if (_books.Count > 0)
                BookModel.EnsureNextIdAbove(_books.Max(b => b.Id));
        }

        public List<BookModel> GetAll() => _books;

        public BookModel? Get(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(BookModel book)
        {
            book.Id = BookModel.NextId();
            _books.Add(book);
        }

        public void Delete(int id)
        {
            var book = Get(id);
            if (book is null)
                return;

            _books.Remove(book);
        }

        public bool Update(int id, BookModel book)
        {
            var index = _books.FindIndex(b => b.Id == id);
            if (index == -1)
                return false;

            _books[index] = book;
            return true;
        }

        public int Count => _books.Count;
    }
}
