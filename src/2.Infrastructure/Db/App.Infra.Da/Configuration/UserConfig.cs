using App.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infra.Db.Configuration
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasIndex(u=>u.NationalCode).IsUnique();
            builder.HasIndex(u => u.PhoneNumber).IsUnique();
            builder.Property(u => u.FullName).IsRequired().HasMaxLength(250);
            builder.Property(u => u.Address).IsRequired().HasMaxLength(500);
            builder.Property(u => u.NationalCode).IsRequired().HasMaxLength(10);
            builder.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(11);
        }
    }
}
