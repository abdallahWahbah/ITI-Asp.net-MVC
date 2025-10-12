using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using _2_CRUD_ef_std_dept_relation.Models;
using _2_CRUD_ef_std_dept_relation.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Controllers
{
    public class StudentController : Controller
    {
        IEntityRepo<Student> studentRepo; // = new StudentRepo();
        IEntityRepo<Department> departmentRepo; // = new DepartmentRepo();
        IStudentEmailExist studentExistance; // = new StudentRepo();

        // constrcutor injection
        public StudentController(IEntityRepo<Student> _studentRepo, 
                                    IEntityRepo<Department> _departmentRepo,
                                    IStudentEmailExist _emailExists) 
        {
            studentRepo = _studentRepo;
            departmentRepo = _departmentRepo;
            studentExistance = _emailExists;
        }

        // Method injection
        //public IActionResult Index([FromServices] IEntityRepo<Department> _deptRepo) // method injection
        //{
        //}

        public IActionResult Index() // Conventionally "Index" view is used to list departments
        {
            var model = studentRepo.GetAll();
            return View(model);
        }
        [HttpGet]
        public IActionResult Create()  //  dropdown menu in the home page
        {
            var depts = departmentRepo.GetAll();
            CreateStudentVM model = new CreateStudentVM() { Student = new Student() };
            model.Departments = depts;
            return View(model);
        }
        [HttpPost]
        public IActionResult Create(CreateStudentVM std) // receive CreateStudentVM as param (automatically in form of "Create" view) using data binder
        {
            if (ModelState.IsValid)
            {
                studentRepo.Insert(std.Student);
                studentRepo.Save();
                return RedirectToAction("Index");
            }
            else
            {
                std.Departments = departmentRepo.GetAll();
                return View(std);
            }
        }
        // GET /department.Details?id=xxx
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            Student model = studentRepo.Get(id.Value);

            if (model == null) return NotFound();

            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            Student std = studentRepo.Get(id.Value);
            if (std == null) return NotFound();

            var depts = departmentRepo.GetAll();
            CreateStudentVM model = new CreateStudentVM() { Student = std };
            model.Departments = depts;

            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(CreateStudentVM std) // using data binder
        {
            studentRepo.Update(std.Student);
            studentRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            studentRepo.Delete(id);
            studentRepo.Save();
            return RedirectToAction("Index");
        }

        public IActionResult checkEmailExistance()
        {
            string email = Request.Query["student.email"];
            bool doesEmailExsist = studentExistance.DoesEmailExist(email);
            if (doesEmailExsist) return Json(false); // check with "Remote" annotation in Student Model
            return Json(true);

        }
    }
}
