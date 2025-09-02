using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class SubMissions
    {
        [Key]
        public int id { get; set; }
        [ForeignKey(nameof(Assigment))]
        public int Assigment_id { get; set; }
        public Assigment Assigment { get; set; } = null!;//Done
        [ForeignKey(nameof(Student))]
        public int Student_id { get; set; }
        public Student Student { get; set; } = null!;//Done

        [Required]
        public DateTime SubmissionDate { get; set; }
        [Column(TypeName ="decimal(5,2)")]
        public decimal? Grade { get; set; }

    }
}
