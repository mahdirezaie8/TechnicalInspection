using App.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace App.Infra.Db.Configuration
{
    public class OldCarRequestConfig : IEntityTypeConfiguration<OldCarRequest>
    {
        public void Configure(EntityTypeBuilder<OldCarRequest> builder)
        {
       builder.HasOne(o => o.User)
    .WithMany(u => u.OldCarRequests)
    .HasForeignKey(o => o.UserId)
    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
