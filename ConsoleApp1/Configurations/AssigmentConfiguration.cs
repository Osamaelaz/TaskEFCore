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
    internal class AssigmentConfiguration : IEntityTypeConfiguration<Assigment>
    {
        public void Configure(EntityTypeBuilder<Assigment> builder)
        {
            builder.HasOne(A => A.Course).WithMany(C => C.Assigments).HasForeignKey(A => A.Course_Id).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
