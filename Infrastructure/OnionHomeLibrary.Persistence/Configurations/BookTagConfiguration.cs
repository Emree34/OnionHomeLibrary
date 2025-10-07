using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnionHomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Persistence.Configurations
{
    public class BookTagConfiguration : BaseConfiguration<BookTag>
    {
        public override void Configure(EntityTypeBuilder<BookTag> builder)
        {
            base.Configure(builder);
            builder.Ignore(x => x.Id);

            builder.HasKey(x => new
            {
                x.BookId,
                x.TagId
            });
        }
    }
}
