using LibraryManagement.Models;
using LibraryManagement.Repository;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class IssueBooksController : Controller
    {
        private readonly IIssueBooksRepo repo;

        private const string RETURN_PASSWORD = "admin123";

        public IssueBooksController(IIssueBooksRepo repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetAllIssueBooks()
        {
            var list = repo.GetAllIssueBooks();
            return Json(new { data = list });
        }

        [HttpPost]
        public IActionResult IssueBook([FromBody] IssueBooks issue)
        {
            try
            {
                repo.IssueBook(issue);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult ReturnBook(Guid id, string password)
        {
            if (password != RETURN_PASSWORD)
                return Json(new { success = false, message = "Wrong password" });
            

            repo.ReturnBook(repo.GetIssueBookById(id),password);

            return Json(new { success = true });
        }
    }
}