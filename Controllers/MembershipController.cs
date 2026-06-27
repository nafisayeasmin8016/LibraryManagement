using LibraryManagement.Models;
using LibraryManagement.Repository;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class MembershipController: Controller
    {
        private readonly IMembershipRepo repo;
        public MembershipController(
            IMembershipRepo repo) { 
            this.repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }
         [HttpPost]
         public IActionResult AddMembership(Membership membership)
         {
             repo.AddMembership(membership);
             return Json(new { success = true, message = "Membership added successfully" });
        }
        public IActionResult GetAllMemberships()
        {
            var memberships = repo.GetAllMemberships();
            return Json(new { data = memberships });
        }
         public IActionResult GetMembershipById(Guid id)
         {
             var membership = repo.GetMembershipById(id);
             return Json(membership);
         }
         public IActionResult DeleteMembership(Guid id)
         {
             repo.RemoveMembership(id);
             return Json(new { success = true, message = "Membership removed successfully" });
         }
          public IActionResult UpdateMembership(Membership membership)
         {
             repo.UpdateMembership(membership);
             return Json(new { success = true, message = "Membership updated successfully" });
        }
    }
}
