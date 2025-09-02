using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required, Column(TypeName = "nvarchar"), MaxLength(200)]
        public string Title { get; set; } = null!;
        [Required, Column(TypeName = "nvarchar"), MaxLength(200)]
        public string Author { get; set; } = null!;
        [Required, Column(TypeName = "nvarchar"), MaxLength(20)]
        public string ISBN { get; set; } = null!;
        [ForeignKey(nameof(Library))]
        public int Library_ID { get; set; }
        public Library Library { get; set; } = null!;//Done

        public ICollection<BookLoans> BookLoans { get; set; } = new HashSet<BookLoans>();//Done
    }
}
