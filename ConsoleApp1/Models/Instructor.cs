using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class Instructor
    {
        [Key]
        public int id { get; set; }
        [Required, Column(TypeName = "nvarchar"), MaxLength(200)]
        public string FullName { get; set; } = null!;
        [Required, Column(TypeName = "nvarchar"), MaxLength(150)]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;//unique
        [Column(TypeName = "nvarchar"), MaxLength(20)]
        [Phone]
        [DataType(DataType.PhoneNumber)]
        public string? Phone { get; set; }
        [Required]
        public DateOnly HireDate { get; set; }
        [ForeignKey(nameof(DepartmentInstructor))]
        public int Dept_Id { get; set; }
        public Department DepartmentInstructor { get; set; } = null!;//Done

        public Department DepartmentManage { get; set; } = null!;//Done

        public ICollection<CourseSchedules> CourseSchedules { get; set; } = new HashSet<CourseSchedules>();//Done
    }
}
