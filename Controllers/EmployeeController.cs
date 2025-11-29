using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Routing_MVC.Controllers
{
    [Area("ApiGroup")]  // MUST match areaName in Program.cs
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return Json(new[] { "Alice", "Bob", "Charlie" });
        }

        public IActionResult Details(int id)
        {
            return Json(new { Id = id, Name = "Alice" });
        }
    }
}
