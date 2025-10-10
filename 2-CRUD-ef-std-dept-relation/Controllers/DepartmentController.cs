using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Controllers
{
    public class DepartmentController : Controller
    {
        ITIDbContext dbContext = new ITIDbContext();
        public IActionResult Index() // Conventionally "Index" view is used to list departments
        {
            List<Department> model = dbContext.Departments.ToList();
            return View(model);
        }
        [HttpGet]
        public IActionResult Create() //  dropdown menu in the home page
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Department dept) // receive Department as param (automatically in form of "Create" view) using data binder
        {
            dbContext.Departments.Add(dept);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET /department.Details?id=xxx
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            Department model = dbContext.Departments.Find(id); //dbContext.Departments.FirstOrDefault(x => x.DeptId == id);

            if(model == null) return NotFound();

            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id == null) return BadRequest();
            Department model = dbContext.Departments.Find(id);

            if (model == null) return NotFound();
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(Department dept) // using data binder
        {
            dbContext.Departments.Update(dept);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(Department dept)
        {
            dbContext.Departments.Remove(dept);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
