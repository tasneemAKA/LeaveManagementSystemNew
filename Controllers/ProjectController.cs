using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystemNew.Controllers
{
    public class ProjectController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
