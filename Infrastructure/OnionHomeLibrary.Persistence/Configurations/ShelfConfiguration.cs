using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnionHomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Persistence.Configurations
{
    public class ShelfConfiguration : BaseConfiguration<Shelf>
    {
        public override void Configure(EntityTypeBuilder<Shelf> builder)
        {
            base.Configure(builder);
            //builder.HasOne(x => x.Room).WithMany(x => x.Shelves).HasForeignKey(x => x.AbcId);
        }
    }
}
