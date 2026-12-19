using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Book.Interfaces;
using BookModel = Book.Models.Book;

namespace core.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookServices _bookServices;

    public BooksController(IBookServices bookServices)
    {
        _bookServices = bookServices;
    }

    // סוג 1: שליפת כל הרשימה
    // כתובת ה-URL תהיה: GET /api/books
    [HttpGet]
    public ActionResult<IEnumerable<BookModel>> GetAll() => _bookServices.GetAll();

    // סוג 2: שליפת פריט בודד לפי מזהה
    // כתובת ה-URL תהיה לדוגמה: GET /api/books/1
    [HttpGet("{id}")]
    public ActionResult<BookModel> GetBookById(int id)
    {
        var book = _bookServices.Get(id);

        if (book is null)
            return NotFound();

        return Ok(book);
    }

    // סוג 3: הוספת פריט חדש
    // כתובת ה-URL תהיה: POST /api/books
    [HttpPost]
    public IActionResult Create([FromBody] BookModel book)
    {
        _bookServices.Add(book);

        // CreatedAtAction מפנה לפעולה שקיימת (GetBookById), לא ל-Create
        return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
    }

    // סוג 4: עדכון פריט קיים
    // כתובת ה-URL תהיה לדוגמה: PUT /api/books/1
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] BookModel book)
    {
        if (id != book.Id)
            return BadRequest();

        var updated = _bookServices.Update(id, book);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    // סוג 5: מחיקת פריט
    // כתובת ה-URL תהיה לדוגמה: DELETE /api/books/1
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var book = _bookServices.Get(id);
        if (book is null)
            return NotFound();

        _bookServices.Delete(id);

        return Content(_bookServices.Count.ToString());
    }
}
