using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Configuration
{
    public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.NameAr)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.NameEn)
                .HasMaxLength(200);

            builder.Property(x => x.Location)
                .HasMaxLength(300);

            builder.Property(x => x.Phone)
                .HasMaxLength(30);

            builder.HasOne(x => x.ParentWarehouse)
                .WithMany(x => x.SubWarehouses)
                .HasForeignKey(x => x.ParentWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            // There can be one main (root) warehouse. Child codes are unique within each parent.
            builder.HasIndex(x => x.ParentWarehouseId)
                .IsUnique()
                .HasFilter("[ParentWarehouseId] IS NULL AND [IsDeleted] = 0");

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}
