using App.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infra.Db.Configuration
{
    public class OperatorConfig : IEntityTypeConfiguration<Operator>
    {
        public void Configure(EntityTypeBuilder<Operator> builder)
        {
            builder.Property(o=>o.Username).IsRequired().HasMaxLength(300);
            builder.Property(o => o.FullName).IsRequired().HasMaxLength(300);
            builder.Property(o => o.Password).IsRequired().HasMaxLength(300);
            builder.HasIndex(o=>o.Username).IsUnique();
        }
    }
}
