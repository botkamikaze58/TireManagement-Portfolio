using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Entities;

namespace TireManagement.DAL.Configuration
{
    public class BrandConfiguration
    : IEntityTypeConfiguration<Brand>
    {
        public void Configure(
            EntityTypeBuilder<Brand> builder)
        {
            builder.ToTable("Brands");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(x => x.NameAr)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.NameEn)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.CountryOfOrigin)
                .HasMaxLength(100);

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}
