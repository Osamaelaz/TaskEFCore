using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class CourseSchedules
    {
        [Key]
        public int id { get; set; }
        [ForeignKey(nameof(Courses))]
        public int Course_id { get; set; }
        public Course Courses { get; set; } = null!;//Done
        [ForeignKey(nameof(Instructors))]
        public int Instructure_id { get; set; }
        public Instructor Instructors { get; set; } = null!;//Done
        [ForeignKey(nameof(classRooms))]
        public int ClassRoom_id { get; set; }
        public ClassRoom classRooms { get; set; } = null!;//Done
        [Required, Column(TypeName = "nvarchar"), MaxLength(20)]
        public string DayOfWeek { get; set; } = null!;
        [Required]
        public TimeOnly StartTime { get; set; }
        [Required]
        public TimeOnly EndTime { get; set; }
    }
}
