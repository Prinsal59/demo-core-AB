using Microsoft.AspNetCore.Mvc;

namespace demo_core_AB.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult add()
        {
            return View();
        }
    }
}
