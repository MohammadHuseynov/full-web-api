using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Models.DomainModels.PersonAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models.Configurations
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {

        public void Configure(EntityTypeBuilder<Person> builder)
        {
            //builder.ToTable("Person", "Person").HasIndex();
            builder.ToTable("Person", "Person");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.FName).IsRequired().HasMaxLength(50);
            builder.Property(p => p.LName).IsRequired().HasMaxLength(50);

        }
    }
}
