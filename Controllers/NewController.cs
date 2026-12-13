using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystemNew.Controllers
{
    public class NewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
