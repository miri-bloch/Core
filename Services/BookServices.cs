using Book.Models;
using Book.Interfaces;
using System.Collections.Generic;
using System.Linq;


namespace Book.Services


public class BookServices : IBookServices
{

        List<Book> Book { get; }
        int nextId = 7;


        public BookServices(){
        Books = new list <Book>
        { 
         { new Book { Id = 1, Title = "תכנות מתקדם", Author = "ישראל ישראלי" },
        new Book { Id = 2, Title = "מבני נתונים", Author = "שרה כהן" },
        new Book { Id = 3, Title = "בסיסי נתונים ו-SQL", Author = "דוד לוי" },
        new Book { Id = 4, Title = "פיתוח צד שרת ב-Node.js", Author = "רבקה פרץ" },
        new Book { Id = 5, Title = "יסודות התכנות ב-C#", Author = "משה אברהמי" },
        new Book { Id = 6, Title = "ארכיטקטורה של מערכות מידע", Author = "לאה גולדשטיין" } 
        };
        }

        public List<Book> GetAll() =>books;
        public Book get(int id)=> Books.FirstOrDefault;

        public void Add(Book book){
            Book.id=nextId++;
            books.Add(book);
        }
        




            public void Delete(int id)
            {
            var book = Get(id);
            if(book is null)
                return;

            Books.Remove(book);
            }



        public void Update(int id, Book book)
        {
            var index = books.FindIndex(p => id == p.Id && p.Id == book.Id);
            if(index == -1)
                return;

            books[index] = book;
        }

        public int Count => Book.Count();

}

}

