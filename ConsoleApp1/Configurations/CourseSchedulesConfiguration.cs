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
    
    internal class CourseSchedulesConfiguration : IEntityTypeConfiguration<CourseSchedules>
    {
        public void Configure(EntityTypeBuilder<CourseSchedules> builder)
        {
            builder.HasOne(CS => CS.Courses).WithMany(C => C.CourseSchedules).HasForeignKey(CS => CS.Course_id).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(CS => CS.Instructors).WithMany(C => C.CourseSchedules).HasForeignKey(CS => CS.Instructure_id).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(CS => CS.classRooms).WithMany(C => C.CourseSchedules).HasForeignKey(CS => CS.ClassRoom_id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
