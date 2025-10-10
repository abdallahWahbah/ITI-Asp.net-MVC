using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using _2_CRUD_ef_std_dept_relation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Controllers
{
    public class StudentController : Controller
    {
        ITIDbContext dbContext = new ITIDbContext();
        public IActionResult Index() // Conventionally "Index" view is used to list departments
        {
            var model = dbContext.Students.Include(s => s.Department).ToList(); // eager laod
            return View(model);
        }
        [HttpGet]
        public IActionResult Create()  //  dropdown menu in the home page
        {
            var depts = dbContext.Departments.ToList();
            CreateStudentVM model = new CreateStudentVM() { Student = new Student() };
            model.DepartmentSelectList = new SelectList(depts, "DeptId", "DeptName");
            return View(model);
        }
        [HttpPost]
        public IActionResult Create(CreateStudentVM std) // receive CreateStudentVM as param (automatically in form of "Create" view) using data binder
        {
            dbContext.Students.Add(std.Student);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        // GET /department.Details?id=xxx
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            Student model = dbContext.Students.Find(id); //dbContext.Students.FirstOrDefault(x => x.Id == id);

            if (model == null) return NotFound();

            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id == null) return BadRequest();
            Student std = dbContext.Students.Find(id);
            if (std == null) return NotFound();

            var depts = dbContext.Departments.ToList();
            CreateStudentVM model = new CreateStudentVM() { Student = std };
            model.DepartmentSelectList = new SelectList(depts, "DeptId", "DeptName");

            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(CreateStudentVM std) // using data binder
        {
            dbContext.Students.Update(std.Student);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
