using Microsoft.AspNetCore.Mvc;

namespace Quantify.Controllers
{
    public class SubjectManagement : Controller
    {
        [Route("Admin/SubjectManager")]
        public IActionResult SubjectManager()
        {
            return View();
        }

        [Route("Admin/AssignSubjectManager")]
        public IActionResult AssignSubjectManager()
        {
            return View();
        }

        [Route("Admin/AssignSubjectToTest")]
        public IActionResult AssignSubjectToTest()
        {
            return View();
        }
    }
}