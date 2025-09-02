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
    internal class ExamResultConfiguration : IEntityTypeConfiguration<ExamResults>
    {
        public void Configure(EntityTypeBuilder<ExamResults> builder)
        {
            builder.HasOne(ER => ER.Student).WithOne(S => S.ExamResults).HasForeignKey<ExamResults>(ER => ER.Student_id).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(ER => ER.Exam).WithOne(E => E.ExamResults).HasForeignKey<ExamResults>(ER => ER.Exam_id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
