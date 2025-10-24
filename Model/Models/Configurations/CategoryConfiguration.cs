using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Models.DomainModels.ProductAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {

        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Category", "Product");
            builder.HasKey(p => p.Id);

            //builder.Property(p => p.FName).IsRequired().HasMaxLength(50);
            //builder.Property(p => p.LName).IsRequired().HasMaxLength(50);

        }
    }
}
