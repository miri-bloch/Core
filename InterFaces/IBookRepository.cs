using System.Collections.Generic;
using KsPizza.Models;

namespace KsPizza.Interfaces
{
    public interface IBookRepository
    {
        List<Book> GetAll();
        Book Get(int id);
        void Add(Book book);
        void Delete(int id);
        void Update(int id, Book book);
        int Count { get; }
    }
}
