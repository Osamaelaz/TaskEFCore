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
    internal class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasOne(E => E.student).WithMany(S => S.Enrollments).HasForeignKey(E => E.Student_id).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(C => C.Course).WithMany(S => S.Enrollments).HasForeignKey(C => C.Course_id).OnDelete(DeleteBehavior.NoAction);
            builder.HasIndex((E) => new { E.Course_id, E.Student_id }).IsUnique();
        }
    }
}
