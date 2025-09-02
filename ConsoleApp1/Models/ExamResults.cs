using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class ExamResults
    {
        [Key]
        public int id { get; set; }
        [ForeignKey(nameof(Exam))]
        public int Exam_id { get; set; }
        public Exam Exam { get; set; } = null!;//DONE
        [ForeignKey(nameof(Student))]
        public int Student_id { get; set; }
        public Student Student { get; set; } = null!;//DONE
        [Required,Column(TypeName ="decimal(5,2)")]
        public int Score { get; set; }


    }
}
