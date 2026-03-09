using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    [Authorize(Roles ="Admin")]
    public class ManageController : Controller
    {
        UserManager<IdentityUser> UserManager;
        RoleManager<IdentityRole> RoleManager;
        SignInManager<IdentityUser> SignInManager;

        public ManageController(UserManager<IdentityUser> _userManager, RoleManager<IdentityRole> _roleManager, SignInManager<IdentityUser> _signInManager)
        {
            UserManager = _userManager;
            RoleManager = _roleManager;
            SignInManager = _signInManager;
        }
        public  IActionResult GetAllUsers()
        {
            var model = UserManager.Users.ToList();
            return View(model);
        }
        public async Task<IActionResult> UpdateRoles(string id) 
        {
            var AllRoles = RoleManager.Roles.ToList();
            List<string> roles = new List<string>();
            foreach (var role in AllRoles) 
            {
                roles.Add(role.Name);
            }
            var user =await UserManager.FindByIdAsync(id);
            var userRoles= await UserManager.GetRolesAsync(user);
            var rolesNotAssignedToUser= roles.Except(userRoles).ToList();
            ViewBag.userRoles = userRoles;
            ViewBag.rolesNotAssignedToUser = rolesNotAssignedToUser;
            return View(user);

        }
        [HttpPost]
        public async Task<IActionResult> UpdateRoles(string id,List<string> RolesToRemove,List<string> RolesToAdd) 
        {
            var user = await UserManager.FindByIdAsync(id);
            await UserManager.RemoveFromRolesAsync(user,RolesToRemove);
            await UserManager.AddToRolesAsync(user,RolesToAdd);
            var u = await UserManager.FindByEmailAsync(User.Identity.Name);
            if (u.Id == id) 
            {
                await SignInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");   
            }
            return RedirectToAction("UpdateRoles","Manage",new {Id=id});
        }

    }
}
