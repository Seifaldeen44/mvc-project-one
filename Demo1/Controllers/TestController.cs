using Demo1.Filters;
using Demo1.Models.ViewModel;
using ITIEntities;
using ITIEntities.Repo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    public class TestController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        [MyExceptionFilter]
        public IActionResult Update()
        {
            int id = int.Parse("fff");
            return View(); 
        }
        //[Authorize(Roles ="student,admin")]
        [Authorize]
        [MyExceptionFilter] 
        public IActionResult Update2()
        {
            int id = int.Parse("20");
            return Content("Update2");
        }
        ////////////////////////////////////////////////////////STATE MANAGMENT///////////////////////////////////////////////////////////////
        public IActionResult AddCookie() 
        {
            int id = 1;
            string Name = "test";
            //Response.Cookies.Append("id",id.ToString());//this is per session to make it longer use the following 
            Response.Cookies.Append("id", id.ToString(),new CookieOptions(){Expires=DateTime.Now.AddMinutes(5)});
            Response.Cookies.Append("name",Name);
            return View();
        }
        public IActionResult ReadCookie()
        {
            int id = int.Parse(Request.Cookies["id"]);
            string name = Request.Cookies["name"];
            return Content($"{id}-{name}");
        } 
        public string Display() {
            //StudentRepo studentRepo = new StudentRepo(); //no need for this after implementing our interface 
            IEntityRepo<Student> s1;//= new StudentRepo();
            //s1.GetAll();
            //s1.GetById(10);
            //s1.Add(new Student() { Name="mahmoud",Age=22,Deptno=100});
            return "<h1>Hello World!!</h1>"; //it's displayed as it is with the tags
        }
        public ViewResult Display2() // here view result to execute the html code to be text/html not text/plain
        {
            Student s1 = new Student() { Id = 10, Name = "hamed", Age = 40 };// to send it to the view you need to share it there how by two methods view data & view bag(this is acutally a wrapper for view data)
            Student s2 = new Student() { Id = 20, Name = "saly", Age = 30 };
            Display2ViewModel model = new Display2ViewModel() { Student = s2 ,X =1000};
            
            ViewData["student"] = s1;
            ViewData["x"] = 20;
            ViewData["y"] = 30;
            ViewBag.z = 50;
            return View(model);
            //    return "<h1>Hello World!!</h1>";
            //return View();//Right click add view RazorView 
            //return View(s2); // here we send s2 as a param so that the Model can see it in the view
            //return View("show"); //you can write in the parameter list of the view method the name of your view if it's not same as the action name 
            //return View("~ this symbol meaning iam standing in my project/views/home/show.cshtml")//this is used when you decide to use a view with a differ name from your action and also to but it in another view not it's own as shown you have put it in the home view not test 
            //here we can make our object and send it to our view display2

        }
        public ViewResult ShowForm()
        {
            return View();
        }
        public int add(int x ,int y) {
            return x+y;
        }
        public int subtract(int x, int y)
        {
            return x - y;
        }
    }
}
