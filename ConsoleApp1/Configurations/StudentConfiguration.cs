using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SIS.Configurations
{
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasIndex(S => S.Email).IsUnique();
            builder.HasOne(S => S.StudentDepartment).WithMany(D => D.Students).HasForeignKey(S => S.Dept_Id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
