using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class BookLoans
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(Book))]
        public int Book_Id { get; set; }
        public Book Book { get; set; } = null!;//Done
        [ForeignKey(nameof(Student))]
        public int Student_Id { get; set; }
        public Student Student { get; set; } = null!;//Done
        [Required]
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

    }
}
