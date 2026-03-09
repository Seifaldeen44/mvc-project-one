using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITIEntities
{
    public class StudentCourse // we made this as this relationship is many to many it could already handeled by the navigation window but because this relation has it's own attribute ;ike student degree so we has to make our table to store this data in 
    {
        [ForeignKey (nameof (Student))]
        public int StudentId {  get; set; }
        [ForeignKey (nameof (Course))]
        public int CrsNo { get; set; }
        public int ? Degree { get; set; } //? enable the nullabilty as the student may haven't yet have his exam 
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
