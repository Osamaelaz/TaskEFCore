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
    public class Student
    {
        [Key]
        public int Id { get; set; }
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
        public DateOnly BirthDate { get; set; }
        [Column(TypeName = "nvarchar"), MaxLength(300)]
        public string? Address { get; set; }

        [ForeignKey(nameof(StudentDepartment))]
        public int Dept_Id { get; set; }
        public Department StudentDepartment { get; set; } = null!;//Done
        public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();//DONE
        public SubMissions SubMissions { get; set; } = null!;//Done
        public ExamResults ExamResults { get; set; } = null!;//Done
        public ICollection<BookLoans> BookLoans { get; set; } = new HashSet<BookLoans>();//Done


    }
}
