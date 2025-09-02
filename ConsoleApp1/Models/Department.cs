using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace SIS.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required, Column(TypeName = "nvarchar"), MaxLength(200)]
        public string Name { get; set; } = null!;//Unique
        [Column(TypeName = "nvarchar"), MaxLength(100)]
        public string? OffLocation { get; set; }
        [ForeignKey(nameof(Instructor_Manager))]
        public int? HeadOfDepartment { get; set; }
        public Instructor Instructor_Manager { get; set; } = null!;//Done
        public ICollection<Instructor> InstructorInDepartment { get; set; } = new HashSet<Instructor>();//Done
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();//Done
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();//Done


    }
}
