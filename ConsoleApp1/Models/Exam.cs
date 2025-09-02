using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class Exam
    {
        [Key]
        public int id { get; set; }
        [ForeignKey(nameof(Course))]
        public int Course_id { get; set; }
        public Course Course { get; set; } = null!;//Done
        [Required]
        public DateTime ExamDate { get; set; }
        [Column(TypeName ="nvarchar"),MaxLength(50),AllowedValues("Midterm","Final")]
        public string Type { get; set; } = null!;
        public ExamResults ExamResults { get; set; } = null!;//Done
    }
}
