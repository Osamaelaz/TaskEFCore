using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS.Models
{
    public class Assigment
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(Course))]
        public int Course_Id { get; set; }
        public Course Course { get; set; } = null!;//Done
        [Required, Column(TypeName = "nvarchar"), MaxLength(200)]

        public string Title { get; set; } = null!;
        [Column(TypeName = "nvarchar(Max)")]
        public string? Description { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public ICollection<SubMissions> SubMissions { get; set; } = new HashSet<SubMissions>();//Done


    }
}
