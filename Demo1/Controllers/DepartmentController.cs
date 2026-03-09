using ITIEntities;
using ITIEntities.Data;
using ITIEntities.Repo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Controllers
{
    public class DepartmentController : Controller
    {
        IUnitofWork unitofwork; //= new DepartmentRepo();
        IEntityRepo<Department> deptRepo;
        ITIContext db = new ITIContext();
        public DepartmentController(IUnitofWork _unitofwork) //ctor injection
        {
            deptRepo = _unitofwork.DeptRepo;
            unitofwork = _unitofwork;

        }
        //[FromServices] this is to specify where is the data coming from (Coming from service in the program.cs (dependency injection))
        //first it searches in the (form data) in which the user canot see the key or value 
        //second it searches in the (routing data) in which the user can see the value
        //third it searches in the (query string data) in which the user can see the key & value
        public IActionResult Show([FromServices]IEntityRepo<Department> d) {
            return Content($"{deptRepo.GetHashCode()}:{d.GetHashCode()}");//this is to check your dependency if it is
                                                                          //Singleton the hash will be the same for both as it is one object and all of them see it
                                                                          //Transient the hash will be differ an new object every time
                                                                          //Scoped the hash will be the same for the same request
        }
        public IActionResult ShowCourses(int ? id) 
        {
            var model = db.Departments.Include(d=>d.Courses).FirstOrDefault(d=>d.DeptId == id);//this is not the best practice as you should have a repo for it but because we dont have a repo for it or time we made it here
            return View(model);
        }
        
        public IActionResult MangeDeptCourse(int? id)
        {
            var model = db.Departments.Include(d => d.Courses).FirstOrDefault(d => d.DeptId == id);//this is not the best practice as you should have a repo for it but because we dont have a repo for it or time we made it here
            var allcourses = db.Courses.ToList();
            var CoursesNotInDept=allcourses.Except(model.Courses).ToList();
            ViewBag.CoursesNotInDept = CoursesNotInDept;
            return View(model);
        }
        [HttpPost]
        public IActionResult MangeDeptCourse(int? id, int[] coursestoremove, int[] coursestoadd)
        {
            var dept = db.Departments.Include(db=>db.Courses).FirstOrDefault(db=>db.DeptId == id);
            foreach (var courseId in coursestoremove)
            {
                Course c = dept.Courses.FirstOrDefault(c=>c.CrsId == courseId);
                dept.Courses.Remove(c); 
            }
            foreach (var item in coursestoadd)
            {
                Course c =db.Courses.FirstOrDefault(c => c.CrsId == item);
                dept.Courses.Add(c);
            }
            db.SaveChanges();
            return RedirectToAction(nameof(ShowCourses), new {id = id});
        }
        public IActionResult Index()
        {
            var model = deptRepo.GetAll();
            //return View(new List<Department>());///sending an empty list instead of a data with model or any other way
            return View(model);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(); 
        }
        [HttpPost]
        //model binder searches by it's own for the data by priorty
        //first it searches in the (form data) in which the user canot see the key or value 
        //second it searches in the (routing data) in which the user can see the value
        //third it searches in the (query string data) in which the user can see the key & value 
        public IActionResult Create(Department dept) //model binder
        {
            deptRepo.Add(dept);
            unitofwork.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Details(int ?id) 
        {
            //return Content("hello from the other side");// to print the statment as it is you should use content text/plain
            if (id == null)
                return BadRequest();

            var model = deptRepo.GetById(id.Value);
            if (model == null)
                return NotFound();
            //return Json(model);//here it returns the details in a json form so no need for view
            //return File("~Images/aa.png","image/png","mahmoud.png");
            //return Redirect("https://google.com");
            //return RedirectPermanent("https://google.com");
            //return RedirectToAction("index", "home", new { x = 15, y = 20 }); Here we have redirectied to action index but i want index from the home controller not my local and x,y are thr params the action needs
            return View(model);
        }
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();
            var model = deptRepo.GetById(id.Value);
            if (model == null)
                return NotFound();
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(Department dept ) //this or Department dept , int id //take a note that model binder canot bind the id automatically as it's name not DeptId so all you need is the following commented statement
        {
            //dept.DeptId = id;
            deptRepo.Update(dept);
            return RedirectToAction(nameof(Index));

        }
       
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();
            var model = deptRepo.GetById(id.Value);  // ← fetch the record
            if (model == null)
                return NotFound();
            return View(model);  // ← show the confirmation view
        }
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int ? id)
        {
            if (id == null)
                return BadRequest();
            deptRepo.Delete(id.Value);
            //unitofwork.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
