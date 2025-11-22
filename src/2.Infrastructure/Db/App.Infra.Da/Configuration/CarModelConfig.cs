using App.Domain.Core.Entities;
using App.Domain.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infra.Db.Configuration
{
    public class CarModelConfig : IEntityTypeConfiguration<CarModel>
    {
        public void Configure(EntityTypeBuilder<CarModel> builder)
        {
            builder.HasData(new CarModel { Id = 1, Model = "206", CompanyType = (CompanyTypeEnum)1 });
            builder.HasData(new CarModel { Id = 2, Model = "405", CompanyType = (CompanyTypeEnum)1 });
            builder.HasData(new CarModel { Id = 3, Model = "پژو پارس", CompanyType = (CompanyTypeEnum)1 });
            builder.HasData(new CarModel { Id = 4, Model = "سورن", CompanyType = (CompanyTypeEnum)1 });
            builder.HasData(new CarModel { Id = 5, Model = "دنا", CompanyType = (CompanyTypeEnum)1 });
            builder.HasData(new CarModel { Id = 6, Model = "تارا", CompanyType = (CompanyTypeEnum)1 });
            builder.HasData(new CarModel { Id = 7, Model = "رانا", CompanyType = (CompanyTypeEnum)1 });
            builder.HasData(new CarModel { Id = 8, Model = "پراید", CompanyType = (CompanyTypeEnum)0 });
            builder.HasData(new CarModel { Id = 9, Model = "کوییک", CompanyType = (CompanyTypeEnum)0 });
            builder.HasData(new CarModel { Id = 10, Model = "شاهین", CompanyType = (CompanyTypeEnum)0 });
            builder.Property(c=>c.Model).IsRequired().HasMaxLength(250);
        }
    }
}
