using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITIEntities
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(20)]
        public string Name { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public string Email { get; set; }
        [ForeignKey(nameof(Department))]
        public int Deptno { get; set; }
        public virtual Department Department { get; set; }
        public virtual List<StudentCourse> StudentCourses { get; set; }
        public override string ToString()
        {
            return $"Id:{Id},Name:{Name},Age:{Age}";
        }
    }
}
