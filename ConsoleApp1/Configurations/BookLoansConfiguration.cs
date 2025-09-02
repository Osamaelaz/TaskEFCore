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
    internal class BookLoansConfiguration : IEntityTypeConfiguration<BookLoans>
    {
        public void Configure(EntityTypeBuilder<BookLoans> builder)
        {
            builder.HasOne(BL => BL.Book).WithMany(B => B.BookLoans).HasForeignKey(BL => BL.Book_Id).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(BL => BL.Student).WithMany(B => B.BookLoans).HasForeignKey(BL => BL.Student_Id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}