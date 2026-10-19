using Book.Models;
using System.Collections.Generic;

    namespace Book.Interfaces{}



    public Interfaces IBookServices
    {
    List<Book> GetAll();

    Book Get(int id);

    void Add(Book book);

    void Delete(int id);

    void Update(int id, Book book);

    int Count { get; }
    }
