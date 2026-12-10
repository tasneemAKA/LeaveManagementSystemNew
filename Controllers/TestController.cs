using LeaveManagementSystemNew.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystemNew.Controllers
{
    public class TestController : Controller //Inheritance formy
    {
        public IActionResult Index()
        {
            var data = new TestViewModel
            {
                Name = "Student at MVC Academy",
                DateOfBirth = new DateTime(2000, 11, 19)
            };
            return View(data);
        }
    }
}
