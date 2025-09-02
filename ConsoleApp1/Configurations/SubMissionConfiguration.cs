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
    internal class SubMissionConfiguration : IEntityTypeConfiguration<SubMissions>
    {
        public void Configure(EntityTypeBuilder<SubMissions> builder)
        {
            builder.HasOne(SB => SB.Assigment).WithMany(A => A.SubMissions).HasForeignKey(SB => SB.Assigment_id).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(SB => SB.Student).WithOne(S => S.SubMissions).HasForeignKey<SubMissions>(SB => SB.Student_id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
