using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [Required,Column(TypeName ="nvarchar"),MaxLength(200)]
        public string Title { get; set; } = null!;
        [Required,MinLength(1)]
        public int Credits { get; set; }//>0
        [ForeignKey(nameof(Department))]
        public int Dept_id { get; set; }
        public Department Department { get; set; } = null!;//Done
        public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();//DONE
        public ICollection<CourseSchedules> CourseSchedules { get; set; } = new HashSet<CourseSchedules>();//Done
        public ICollection<Assigment> Assigments { get; set; } = new HashSet<Assigment>();//Done
        public ICollection<Exam> Exams { get; set; } = new HashSet<Exam>();//Done

    }
}
