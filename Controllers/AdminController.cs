using Microsoft.AspNetCore.Mvc;

namespace Quantify.Controllers
{
    public class AdminController : Controller
    {
        [Route("Admin/Dashboard")]
        public IActionResult Dashboard()
        {
            return View();
        }

        [Route("Admin/Test")]
        public IActionResult Test()
        {
            return View();
        }

        [Route("Admin/gradePattern")]
        public IActionResult gradePattern()
        {
            return View();
        }

        [Route("Admin/MonitorTest")]
        public IActionResult MonitorTest()
        {
            return View();
        }

        [Route("Admin/ApprovedByInstitute")]
        public IActionResult ApprovedByInstitute()
        {
            return View();
        }
    }
}