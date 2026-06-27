using LibraryManagement.Repository;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;

namespace LibraryManagement.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookRepo repo;
        public BookController(IBookRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddBook(Books book)
        {
            repo.AddBook(book);
            return Json(new { success = true, message = "Book added successfully" });
        }

        public IActionResult GetAllBooks()
        {
            var Books = repo.GetAllBooks();
            return Json(new { data = Books });
        }

        public IActionResult GetBookById(Guid id)
        {
            var book = repo.GetBookById(id);
            return Json(book);
        }
        [HttpPost]
        public IActionResult DeleteBook(Guid id)
        {
            repo.RemoveBook(id);
            return Json(new { success = true, message = "Book removed successfully" });
        }
        public IActionResult UpdateBook(Books book)
        {
            repo.UpdateBook(book);
            return Json(new { success = true, message = "Book updated successfully" });
        }

    }
}
