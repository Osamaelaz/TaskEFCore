using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class Library
    {
        [Key]
        public int Id { get; set; }
        [Required, Column(TypeName = "nvarchar"), MaxLength(200)]
        public string Name { get; set; } = null!;
        [Required, Column(TypeName = "nvarchar"), MaxLength(200)]
        public string Location { get; set; } = null!;
        public ICollection<Book> Book { get; set; } = new HashSet<Book>();//Done

    }
}
