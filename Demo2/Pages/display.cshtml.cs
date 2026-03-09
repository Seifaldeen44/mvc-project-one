using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Demo2.Pages
{
    public class DisplayModel: PageModel
    {
        public string Name { get; set; } = "Mahmoud";
        [BindProperty]//this is used to make the Id property binded without needing the parameter in the onpost method 
        public int Id { get; set; } 
        public void OnGet() 
        {
           Id = 80;
        }
        public void OnPost()
        //public void OnPost(int id)
        {
            //Id = 1000;
            //Id = id;
        }
    }
}
