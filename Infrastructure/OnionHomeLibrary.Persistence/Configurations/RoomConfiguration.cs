using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnionHomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Persistence.Configurations
{
    public class RoomConfiguration : BaseConfiguration<Room>
    {
        public override void Configure(EntityTypeBuilder<Room> builder)
        {
            base.Configure(builder);
            //builder.HasMany(x => x.Shelves).WithOne(x => x.Room).HasForeignKey(x => x.AbcId);
        }
    }
}
