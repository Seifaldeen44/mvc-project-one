using System.ComponentModel.DataAnnotations;

namespace Demo1.Models.ViewModel
{
    public class RegisterVM
    {
        [Required,StringLength(100,MinimumLength =5)]
        public string Email { get; set; }
        [Required,MinLength(6)]
        public string password {  get; set; }
        [Required,Compare("password")]
        public string CPassword { get; set; }
    }
}
