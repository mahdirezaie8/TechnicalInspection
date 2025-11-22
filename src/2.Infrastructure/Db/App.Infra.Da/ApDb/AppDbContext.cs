using App.Domain.Core.Entities;
using App.Infra.Db.Configuration;
using Microsoft.EntityFrameworkCore;

namespace App.Infra.Db.ApDb
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CarConfig());
            modelBuilder.ApplyConfiguration(new CarModelConfig());
            modelBuilder.ApplyConfiguration(new OperatorConfig());
            modelBuilder.ApplyConfiguration(new RequestConfig());
            modelBuilder.ApplyConfiguration(new UserConfig());
            modelBuilder.ApplyConfiguration(new OldCarRequestConfig());
        }
        public DbSet<User> Users { get; set; }
        public DbSet<CarModel> CarModels { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<OldCarRequest> OldCarRequests { get; set; }
        public DbSet<Operator> Operators { get; set; }
        public DbSet<Request> Requests { get; set; }
    }
}
