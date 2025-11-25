using Microsoft.AspNetCore.Mvc;

namespace Quantify.Views.QuestionManagement
{
    public class AllQuestions : Controller
    {
        [Route("Admin/AllQuestions")]
        public IActionResult AllQuestionsPage()
        {
            return View();
        }
    }
}