using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using KsPizza.Interfaces;
using KsPizza.Models;
using Microsoft.AspNetCore.Hosting;

namespace Book.Services

public class BookRepository : IBookRepository
{
 public BookRepository(IWebHostEnvironment webHost)
        {
            filePath = Path.Combine(webHost.ContentRootPath, "Data", "Book.json");
            using var jsonFile = File.OpenText(filePath);
            books = JsonSerializer.Deserialize<List<Book>>(jsonFile.ReadToEnd(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<Book>();
        }

        private void Save() => File.WriteAllText(filePath, JsonSerializer.Serialize(books));

        public Book Get(int id) => books.FirstOrDefault(b => b.Id == id);


        public void Add(Book book)
             {
            book.Id = books.Count == 0 ? 1 : books.Max(b => b.Id) + 1;;
            books.Add(book);
            Save();
            }

            public void Delete(int id)
            {
            var book = Get(id);
            if (book is null)
                return;

            books.Remove(book);
            Save();
            }

            public void Update(Book book )
            {
            var index = books.FindIndex(b => b.Id == book.Id);
            if (index == -1)
                return;

            books[index] = book;
            Save();
            }

            public int Count => books.Count;
}


