using ITIEntities;
using ITIEntities.Repo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Demo2.Pages.Departments
{
    public class IndexModel : PageModel
    {
        IUnitofWork unitofWork;
        public IndexModel(IUnitofWork _unitofWork)
        {
            unitofWork = _unitofWork;
        }
        public List<Department> Depts { get; set; }
        public void OnGet()
        {
            Depts = unitofWork.DeptRepo.GetAll();
        }
    }
}
