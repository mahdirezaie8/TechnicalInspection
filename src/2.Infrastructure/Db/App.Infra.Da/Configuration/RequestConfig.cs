using App.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace App.Infra.Db.Configuration
{
    public class RequestConfig : IEntityTypeConfiguration<Request>
    {
        public void Configure(EntityTypeBuilder<Request> builder)
        {
           builder.HasOne(r => r.User)
    .WithMany(u => u.Requests)
    .HasForeignKey(r => r.UserId)
    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
