using BookModel = Book.Models.Book;
using System.Collections.Generic;

namespace Book.Interfaces
{
    public interface IBookServices
    {
        List<BookModel> GetAll();

        BookModel? Get(int id);

        void Add(BookModel book);

        void Delete(int id);

        bool Update(int id, BookModel book);

        int Count { get; }
    }
}
