using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }
        public int Student_id { get; set; }
        public Student student { get; set; } = null!;//DONE
        public int Course_id { get; set; }
        public Course Course { get; set; } = null!;//DONE
        [Column(TypeName ="decimal(10,2)")]
        public decimal? Grade { get; set; }

    }
}
