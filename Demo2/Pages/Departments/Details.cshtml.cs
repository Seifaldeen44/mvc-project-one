using ITIEntities;
using ITIEntities.Repo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Demo2.Pages.Departments
{
    public class DetailsModel : PageModel
    {
        IUnitofWork unitofWork;
        public DetailsModel(IUnitofWork _unitofWork)
        {
            unitofWork = _unitofWork;
        }
        public Department Dept { get; set; }
        public IActionResult OnGet(int ? id)
        {
            if (id == null) 
                return BadRequest();
           Dept= unitofWork.DeptRepo.GetById(id.Value);
            if (Dept == null)
                return NotFound();
            return Page();
        }
    }
}
