using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITIEntities
{
    public class Department
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.None)] // to make it not identity
        public int DeptId { get; set; }
        [Required,MaxLength(50)]
        public string DeptName { get; set; }
        
        public int Capacity { get; set; }

        //List<Student> Students { get; set; } = new List<Student>();

        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>(); // here we used hash set to make sure of the uniqueness of the entry(student can't be entered two times with the same data)
        public virtual List<Course> Courses { get; set; } 
    }
}
