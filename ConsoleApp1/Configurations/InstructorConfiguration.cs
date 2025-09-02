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
    internal class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasIndex(I => I.Email).IsUnique();
            builder.HasOne(I => I.DepartmentInstructor).WithMany(D => D.InstructorInDepartment).HasForeignKey(I => I.Dept_Id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
