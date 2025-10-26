using _3_cookie_session_actionFilter_auth.CustomFilters;
using _3_cookie_session_actionFilter_auth.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _3_cookie_session_actionFilter_auth.Controllers
{
    //[MyExceptionFilter] // (when putting filter here) this filter will work
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        [MyExceptionFilter] // apply filter to this action
        public IActionResult About()
        {
            //int x = int.Parse("Hello"); // this throws exception
            Console.WriteLine("About Action");
            ViewBag.hello = "Your application description Page.";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
