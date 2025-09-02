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
    internal class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasIndex(B => B.ISBN).IsUnique();
            builder.HasOne(B => B.Library).WithMany(L => L.Book).HasForeignKey(B => B.Library_ID).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
