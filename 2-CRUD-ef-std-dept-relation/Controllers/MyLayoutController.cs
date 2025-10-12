using Microsoft.AspNetCore.Mvc;

namespace _2_CRUD_ef_std_dept_relation.Controllers
{
    public class MyLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }
    }
}
