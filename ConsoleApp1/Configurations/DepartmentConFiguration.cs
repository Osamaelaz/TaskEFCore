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
    internal class DepartmentConFiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasIndex(D=>D.Name).IsUnique();

            builder.HasOne(D => D.Instructor_Manager).WithOne(I => I.DepartmentManage).HasForeignKey<Department>(D => D.HeadOfDepartment).OnDelete(DeleteBehavior.NoAction);
           
        }
    }
}
