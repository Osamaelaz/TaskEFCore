using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class ClassRoom
    {
        [Key]
        public int id { get; set; }
        [Required, Column(TypeName = "nvarchar"), MaxLength(100)]

        public string Building { get; set; } = null!;
        [Required, Column(TypeName = "nvarchar"), MaxLength(50)]

        public string RoomNumber { get; set; } = null!;
        [Required,MinLength(1)]
        public int Capacity { get; set; }//>0
        public ICollection<CourseSchedules> CourseSchedules { get; set; } = new HashSet<CourseSchedules>();//Done
    }
}
