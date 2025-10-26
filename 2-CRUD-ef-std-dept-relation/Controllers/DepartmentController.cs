using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using _2_CRUD_ef_std_dept_relation.Models.ViewModels;
using _2_CRUD_ef_std_dept_relation.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Controllers
{
    ////////////////////
    ///

    ////////////////////////////////////
    ///Routing
    // we depend mainly on actions naming convension

    // open "program.cs", "MapControllerRoute()", you find that we pass three params only, controller/action/id
    // we can add forth one but we use minimal route, so we can pass it in the query and receive it in the action using Request.Form (post is better than get for security)
    ////////////////////////////////////


    // [Route("Hamada")] GET Hamada/... instead of Get Department/...
    // [Route("Hamada/{action=Index}/{id?:int}")] // Get Hamada/(default action is Index)/(id optional and int)
    public class DepartmentController : Controller
    {
        //IEntityRepo<Department> departmentRepo;
        DepartmentRepo departmentRepo;
        DepartmentCourseRepo departmentCourseRepo;
        StudentCourseRepo studentCourseRepo;

        // constrcutor injection
        public DepartmentController(DepartmentRepo _deptReop,
                                    DepartmentCourseRepo _departmentCourseRepo,
                                    StudentCourseRepo _studentCourseRepo) 
        {
            departmentRepo = _deptReop;
            departmentCourseRepo = _departmentCourseRepo;
            studentCourseRepo = _studentCourseRepo;
        }


        //[Route("Hamada")] >>> // GET Department/Hamada instead of Department/Index
        public IActionResult Index() // Conventionally "Index" view is used to list departments
        {
            List<Department> model = departmentRepo.GetAll();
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
            departmentRepo.Insert(dept);
            departmentRepo.Save();
            return RedirectToAction("Index");
        }

        // GET /department.Details?id=xxx
        public IActionResult Details(int? id) // must be "id" cause it's named in "program.cs" as "id"
        {
            if (id == null) return BadRequest();

            Department model = departmentRepo.Get(id.Value);

            if(model == null) return NotFound();

            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            Department model = departmentRepo.Get(id.Value);

            if (model == null) return NotFound();
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(Department dept) // using data binder
        {
            departmentRepo.Update(dept);
            departmentRepo.Save();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(Department dept)
        {
            departmentRepo.Delete(dept.DeptId);
            departmentRepo.Save();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult EditCourses(int id)
        {
            var model = departmentCourseRepo.GetDepartmentCourse(id);
            return View(model);
        }
        [HttpPost]
        public IActionResult EditCourses(PostDepartmentCourseUpdateMV model)
        {
            departmentCourseRepo.UpdateDepartmentCourses(model);
            departmentCourseRepo.Save();
            return RedirectToAction("index");
        }
        [HttpGet]
        public IActionResult ViewCourses(int id)
        {
            var model = departmentCourseRepo.GetDepartmentWithCourses(id);
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult UpdateStudentDegrees(int deptId, int crsId)
        {

            var dept = departmentRepo.GetDepartmentWithStudents(deptId);
            var course = departmentCourseRepo.GetCourseById(crsId);
            ViewBag.crs = course;
            return View(dept);
        }
        [HttpPost]
        public IActionResult UpdateStudentDegrees(int deptId, int crsid, Dictionary<int, int> degree)
        {
            foreach(var item in degree)
            {
                studentCourseRepo.AddStudentWithDegree(crsid, item.Key, item.Value);
            }
            studentCourseRepo.Save();
            return RedirectToAction("index");
        }
    }
}
