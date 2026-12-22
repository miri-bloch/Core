using System.Collections.Generic;
using BookModel = Book.Models.Book;

namespace Book.Interfaces
{
    public interface IBookRepository
    {
        List<BookModel> GetAll();
        BookModel? Get(int id);
        void Add(BookModel book);
        void Delete(int id);
        void Update(int id, BookModel book);
        int Count { get; }
    }
}
