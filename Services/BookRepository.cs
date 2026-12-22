using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Book.Interfaces;
using BookModel = Book.Models.Book;
using Microsoft.AspNetCore.Hosting;

namespace Book.Services
{
    public class BookRepository : IBookRepository
    {
        private readonly string _filePath;
        private readonly List<BookModel> _books;

        public BookRepository(IWebHostEnvironment webHost)
        {
            _filePath = Path.Combine(webHost.ContentRootPath, "Data", "books.json");

            var json = File.Exists(_filePath) ? File.ReadAllText(_filePath) : "[]";

            _books = JsonSerializer.Deserialize<List<BookModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<BookModel>();
        }

        private void Save() => File.WriteAllText(_filePath, JsonSerializer.Serialize(_books));

        public List<BookModel> GetAll() => _books;

        public BookModel? Get(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(BookModel book)
        {
            book.Id = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
            _books.Add(book);
            Save();
        }

        public void Delete(int id)
        {
            var book = Get(id);
            if (book is null)
                return;

            _books.Remove(book);
            Save();
        }

        public void Update(int id, BookModel book)
        {
            var index = _books.FindIndex(b => b.Id == id);
            if (index == -1)
                return;

            book.Id = id;
            _books[index] = book;
            Save();
        }

        public int Count => _books.Count;
    }
}
