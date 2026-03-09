using Demo1.Models.ViewModel;
using ITIEntities.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Security.Claims;

namespace Demo1.Controllers
{
    public class AccountController : Controller
    {
        UserManager<IdentityUser> userManager;
        RoleManager<IdentityRole> roleManager;   
        SignInManager<IdentityUser> signInManager;
        public AccountController(
            UserManager<IdentityUser>_userManager,
            RoleManager<IdentityRole> _roleManager,
            SignInManager<IdentityUser> _signInManager
            )
        {
            userManager = _userManager;
            roleManager = _roleManager;
            signInManager = _signInManager;
        }
        public IActionResult Register() 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (!ModelState.IsValid) 
                return View(model);
            var user = new IdentityUser { Email = model.Email ,UserName = model.Email};
           var res= await userManager.CreateAsync(user,model.password);
            if (res.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "instructor");
                await signInManager.SignInAsync(user,false);
                return RedirectToAction("index", "home");
                //return Content("succeded");
            }
            else
            {
                foreach (var item in res.Errors)
                {
                    ModelState.AddModelError("",$"{item.Code}:{item.Description}");
                }
                return View(model);
            }
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            //if (model.UserName == "aly")
            //{
            //    ModelState.AddModelError("","UserName OR Password Is Incorrect");//empty string to not specify with field will have this error
            //    return View(model);

            //}
            //Claim c1 = new Claim(ClaimTypes.Name, model.UserName);
            //Claim c2 = new Claim(ClaimTypes.Email,"a@a.a");
            //Claim c3 = new Claim(ClaimTypes.Role, "Admin");
            //Claim c4 = new Claim(ClaimTypes.Role, "Instructor");
            //ClaimsIdentity ci = new ClaimsIdentity("Cookies");
            //ci.AddClaim(c1);
            //ci.AddClaim(c2);
            //ci.AddClaim(c3);
            //ci.AddClaim(c4);
            //ClaimsPrincipal cp = new ClaimsPrincipal();
            //cp.AddIdentity(ci);
            //await HttpContext.SignInAsync(cp);    
            //return RedirectToAction("Index", "Home");

            var res =await signInManager.PasswordSignInAsync(model.UserName, model.Password,false,true);
            if (res.Succeeded) 
            {
                return RedirectToAction("index", "home");
            }
            else
            {
                ModelState.AddModelError("","Invalid UserName OR Password");
                return View(model);
            }
            //this is The second option to check seperatlly 
            //var user = await userManager.FindByEmailAsync(model.UserName);
            //await userManager.CheckPasswordAsync(user , model.Password);
        }
        public async Task<IActionResult> Logout()
        {
            //await HttpContext.SignOutAsync();
            //return RedirectToAction("Index", "Home");
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

    }
}
