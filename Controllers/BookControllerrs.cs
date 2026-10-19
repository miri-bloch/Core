using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Book.Models;
using Book.Services;
using Book.Interfaces;


namespace core.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
private IBookServices bookServices ;
        public BookController(IBookServices bookServices)
        {
            this.bookServices = bookServices;
        }


    // סוג 1: שליפת כל הרשימה
    // כתובת ה-URL תהיה: GET /api/books
    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetAll()=> bookService.GetAll();




    // סוג 2: שליפת פריט בודד לפי מזהה
    // כתובת ה-URL תהיה לדוגמה: GET /api/books/1
    [HttpGet("{id}")]
    public ActionResult<Book> GetBookById(int id)
    {
        var book = _books.bookService.get(id);

        if (book == null)
        {
            return NotFound(); 
        }

        return Ok(book); 
    }



    [httpPost]
    {

        public IActionResult Create(Book book)
        {
          bookService.Add(book);
            return CreatedAtAction(nameof(Create), new {id=book.Id}, book);
        }
    }



    [HttpPut("{id}")]
        public IActionResult Update(int id, Book book)
        {
            if (id != book.Id)
                return BadRequest();

            var existingBook = bookService.Get(id);
            if (existingBook is null)
                return  NotFound();

            bookService.Update(id, book);

            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = bookService.Get(id);
            if (book is null)
                return  NotFound();

            bookService.Delete(id);

            return Content(bookService.Count.ToString());
        }
        
}