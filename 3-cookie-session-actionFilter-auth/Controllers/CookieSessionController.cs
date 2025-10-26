using Microsoft.AspNetCore.Mvc;

namespace _3_cookie_session_actionFilter_auth.Controllers
{
    public class CookieSessionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult WriteCookie()
        {
            // Cookies are stored at the client side,,,,,,,session is stored on the server


            ///////////////////////////// COOKIES
            int id = 10;
            string name = "Abdallah";
            //Response.Cookies.Append("id", id.ToString());
            // the default expire time for cookie is session, but you can change it "below" using .AddMinutes or .AddHours......
            Response.Cookies.Append("id", id.ToString(), new CookieOptions() { Expires = DateTime.Now.AddMinutes(5) });
            Response.Cookies.Append("firstName", name);


            ///////////////////////////// SESSION >>>>>>> don't forget to enable session middleware and inject session in "program.cs"
            HttpContext.Session.SetInt32("mySessionId", 155);
            HttpContext.Session.SetString("mySessionString", "Wahbah");

            return Content("Cookies and Session written successfully!");
        }
        public IActionResult ReadCookie()
        {
            ///////////////////////////// COOKIES
            ViewBag.id = Request.Cookies["id"];
            ViewBag.name = Request.Cookies["firstName"];

            ///////////////////////////// SESSION
            ViewBag.mySessionId = HttpContext.Session.GetInt32("mySessionId") ?? 0;
            ViewBag.mySessionName = HttpContext.Session.GetString("mySessionString") ?? "";

            return View();
        }
    }
}
