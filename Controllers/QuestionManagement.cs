using Microsoft.AspNetCore.Mvc;

namespace Quantify.Controllers
{
    public class QuestionManagement : Controller
    {
        [Route("Admin/Question")]
        public IActionResult Question()
        {
            return View();
        }

        [Route("Admin/Questionlist")]
        public IActionResult Questionlist()
        {
            return View();
        }

        [HttpPost]
        [Route("Admin/Question")]
        public IActionResult Question(string handler, [FromForm] string subject, [FromForm] string questionCode,
            [FromForm] string questionText, [FromForm] string explanatoryText, [FromForm] IFormFile uploadFile)
        {
            if (handler == "SaveManual")
            {
                // Handle manual question entry
                // Save questionCode, questionText, explanatoryText, options to database
                return RedirectToAction("Question");
            }
            else if (handler == "UploadFile")
            {
                // Handle file upload
                if (uploadFile != null && uploadFile.Length > 0)
                {
                    // Process the uploaded file
                    return RedirectToAction("Question");
                }
            }

            return View();
        }
    }
}