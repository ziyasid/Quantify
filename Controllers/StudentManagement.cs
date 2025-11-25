using Microsoft.AspNetCore.Mvc;

namespace Quantify.Controllers
{
    public class StudentManagement : Controller
    {
        [Route("Admin/CreateStudent")]
        public IActionResult CreateStudent()
        {
            return View();
        }

        [Route("Admin/StudentManager")]
        public IActionResult StudentManager()
        {
            return View();
        }

        [Route("Admin/LoginIssues")]
        public IActionResult LoginIssues()
        {
            return View();
        }
    }
}