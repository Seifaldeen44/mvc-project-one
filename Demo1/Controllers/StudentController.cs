using Demo1.Models.ViewModel;
using ITIEntities;
using ITIEntities.Repo;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    public class StudentController : Controller
    {
        //IEntityRepo<Student> stdRepo = new StudentRepo();
        IEntityRepo<Student> stdRepo;//= new StudentRepo();
        IEntityRepo<Department> deptrepo;//= new DepartmentRepo(); //this is here to make sure the user choose from a drop down list of the department that was already created 
        public StudentController(IEntityRepo<Department> _deptrepo , IEntityRepo<Student> _stdrepo)
        {
            stdRepo = _stdrepo;
            deptrepo = _deptrepo;
        }
        public IActionResult Index()
        {
            var model = stdRepo.GetAll("Department");
            return View(model);
        }
        public IActionResult Create() 
        {
            ViewBag.depts = deptrepo.GetAll();
            return View();
        }
        [HttpPost]
        public IActionResult Create(StudentVM student)//student VM is just a class for validation
        {
            if (!ModelState.IsValid)
            {
                ViewBag.depts = deptrepo.GetAll();
                return View(student);
            }
            Student std = new Student()
            {
                Name = student.Name,
                Age = student.Age,
                Deptno = student.DeptNo,
                Email =student.Email
            };
            stdRepo.Add(std);
            return RedirectToAction("Index");
        }
        //public IActionResult CheckEmail(string email,int ? Id) 
        public IActionResult CheckEmail(string email)
        {
            //var std = stdRepo.GetAll().FirstOrDefault(s=>s.Email == email);
            var std = stdRepo.FindAll(s=>s.Email == email)?.First();//huge difference  the get all get all records and then return if it is dublicate or not 
            //find all execute the condition we give to it upon just our email column (this cause less over head to the server)
            //**/note/**// if you are using this too much as Mahmoud Abdelkader i suggest you can make this email column with an index in you database to find the wanted record faster
            if (std == null) 
            {
                return Json("True");
            }
            return Json($"Email{email} Already Exists"); 
        }
        //[HttpPost]
        //[ActionName("CheckEmail")]
        //public IActionResult CCheckEmail(string email, int?id)
        //{
        //    var std = stdRepo.GetAll().FirstOrDefault(s => s.Email == email);
        //    if (id == )
        //    {
        //        return Json("True");
        //    }
        //    else 
        //    {
        //        return Json("You canot update with another user Email");
        //    }
        //    if (std == null)
        //    {
        //        return Json("True");
        //    }
        //    return Json($"Email{email} Already Exists");
        //}
    }
}
