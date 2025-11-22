using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Domain.Core.Enums;
using App.Infra.Db.ApDb;
namespace App.Infra.DA.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly AppDbContext _dbContext;
        public CarRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public int Add(Car car)
        {
            _dbContext.Cars.Add(car);
            _dbContext.SaveChanges();
            return car.Id;
        }
        public CarDto? GetCar(string plateNumber,int modelid)
        {
            return _dbContext.Cars
                .Where(c => c.PlateNumber == plateNumber&&c.carModelId==modelid)
                .Select(c => new CarDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    PlateNumber = c.PlateNumber,
                    ProductionYear = c.ProductionYear,
                }).FirstOrDefault();
        }
        public int GetProductYearCar(int id)
        {
            return _dbContext.Cars.Where(c=>c.Id == id).Select(c=>c.ProductionYear).First();
        }
        public CompanyTypeEnum GetCompanyByCarID(int id)
        {
            return _dbContext.Cars.Where(c=>c.Id==id).Select(c=>c.CarModel.CompanyType).FirstOrDefault();
        }
    }
}
