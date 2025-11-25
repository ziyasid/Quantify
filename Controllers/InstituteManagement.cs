using Microsoft.AspNetCore.Mvc;

namespace Quantify.Controllers
{
    public class InstituteManagement : Controller
    {
        [Route("Admin/InstituteManager")]
        public IActionResult InstituteManager()
        {
            return View();
        }

        [Route("Admin/SubscriptionManager")]
        public IActionResult SubscriptionManager()
        {
            return View();
        }

        [Route("Admin/InactiveManager")]
        public IActionResult InactiveManager()
        {
            return View();
        }
    }
}