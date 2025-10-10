using _1_MVC_basics.Models;
using Microsoft.AspNetCore.Mvc;

namespace _1_MVC_basics.Controllers
{
    public class MyTestController : Controller // the controller name must end with "Controller"
    {
        // functions here ara called "actions"
        // action must be public instance method (non-static)



        // GET: MyTest/DisplayMessage >>> //https://localhost:7159/MyTest/DisplayMessage
        public string DisplayMessage()
        {
            return "Hello from the other side";
        }


        // GET: MyTest/ShowArithmaricResult
        public ViewResult ShowArithmaricResult()
        {
            // right click anywhere inside this function, Add View, Razor View, uncheck "use a layout page"
            // it will create "MyTest" folder (in the Views folder) which is the same name as the controller
            // and inside of it will create "ShowArithmaricResult.cshtml" file >>>> write your html there
            return View(); // it will look for "ShowArithmaricResult.cshtml" file in "MyTest" folder, if not exists, search in "shared" folder
            //return View("~/view/home/ShowArithmaricResult.cshtml"); // if the file in view/home
        }


        // GET MyTest/DifferenctReturns >>> it will consider id=0 if you didn't write "?id=xxx"
        // GET MyTest/DifferenctReturns?id=1
        public IActionResult DifferenctReturns(int id) // you must pass "id" as it is
        {
            Student std = new Student() { Id = 99, Name = "Alyaa", Age = 88 };
            if(id == 0)
            {
                //return Content("Hello from the <h1>other</h1> side"); // default ContentType is text/plain
                return new ContentResult
                {
                    Content = "Hello from the <h1>other</h1> side",
                    ContentType = "text/html"
                };
            }
            if (id == 1)
            {
                return Json(std);
            }
            if(id == 2)
            {
                return NotFound(); // HTTP ERROR 404
            }
            if(id == 3)
            {
                //return Redirect("http://www.google.com");
                return RedirectPermanent("https://chatgpt.com/"); // it will always redirect to google even if you changed it later cause it saved it in the memory (unless google changed its domain)
            }
            if(id == 4)
            {
                return File("~/images/1.jpeg", "image/jpeg", "newImageDownloadingName.jpeg"); // params(path, type, file download name) >>> type (text/plain    image/jpeg)
            }
            return View();
        }


        // GET: MyTest/Details
        public ViewResult Details()
        {
            int num = 10;
            string name = "Aboda";
            Student student = new Student() { Id = 99, Name = "Ebrahim", Age = 50 };
            List<Student> outer_Students = new List<Student>()
            {
                new Student() {Id = 2, Name = "Abdallah", Age = 27},
                new Student() {Id = 3, Name = "Mahmoud", Age = 29},
                new Student() {Id = 4, Name = "Abdelbary", Age = 22},
                new Student() {Id = 5, Name = "Wahbah", Age = 35},
            };

            
            // "ViewData": sending data to the view usign ViewData
            ViewData["outer_name"] = name;
            ViewData["number1"] = num;
            ViewData["std"] = student;


            // "ViewBag": sending data to the view usign ViewBag
            ViewBag.number99 = num;
            ViewBag.std99 = student;
            ViewBag.name = name;

            //return View(); 
            return View(outer_Students); // "Model": third way to send data
        }


        // GET: MyTest/DetailsWithModelObject
        public ViewResult DetailsWithModelObject() // best way to send data
        {
            // if you have multiple things to send to the view, make a class inside Model folder and include all of them inside of it
            List<string> departments = ["CS", "ER", "ACC", "ENG"];
            List<Student> outer_Students = new List<Student>()
            {
                new Student() {Id = 2, Name = "Abdallah", Age = 27},
                new Student() {Id = 3, Name = "Mahmoud", Age = 29},
                new Student() {Id = 4, Name = "Abdelbary", Age = 22},
                new Student() {Id = 5, Name = "Wahbah", Age = 35},
            };

            StudentsDepartments sd = new StudentsDepartments()
            {
                Stds = outer_Students,
                Depts = departments
            };

            return View(sd);
        }


        // GET: MyTest/Add >>>>> if you didn't pass in the url "num1" or "num2" >>> it will assign 0 to it >>> so we use "? nullish operator" and "?? coalesce operator" to differentiate between null and zero (for logic use)
        // GET: MyTest/Add?num1=14&num2=16
        public int Add(int? num1, int? num2)
        { 
            return (num1 ?? 0) + (num2 ?? 0);
        }


        // GET: MyTest/Add
        // GET: MyTest/Add?num1=14&num2=16
        public int subtract(int? num1, int? num2) 
        {
            // model bider action param  (form data, route data, query data)
            // search in "Form" (if form method is ""post"", you will have access to num1, num2 in the form)
            // then "route data" (if the form action return data (action="/MyTest/Subtract?num1=90&num2=10")
            // then "query data" (if form method is ""get"", you will have access to num1, num2 in the form)


            // i am coming to this function from "ShowArithmaticResult" view in the form action
            //return (num1 ?? 0) - (num2 ?? 0);


            // passing data from view (form) to controller
            //int x = int.Parse(Request.Query["num1"]); // if method if "get" we use "Query[]" 
            //int y = int.Parse(Request.Query["num2"]);

            int x = int.Parse(Request.Form["num1"]); // if method if "get" we use "Form[]" 
            int y = int.Parse(Request.Form["num2"]);

            return x - y;
        }
    }
}
