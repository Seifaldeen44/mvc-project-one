using ITIEntities;
using ITIEntities.Repo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Demo2.Pages.Departments
{
    public class CreateModel : PageModel
    {
        IUnitofWork unitofWork;
        public CreateModel(IUnitofWork _unitofWork)
        {
            unitofWork = _unitofWork;
        }
        [BindProperty]
        public Department Dept { get; set; }
        public void OnGet()
        {

        }
        public IActionResult OnPost()
        {
            if (ModelState.IsValid) 
            {
                unitofWork.DeptRepo.Add(Dept);
                unitofWork.SaveChanges();
                return RedirectToPage("index");
            }
            return Page();
        }
    }
}
