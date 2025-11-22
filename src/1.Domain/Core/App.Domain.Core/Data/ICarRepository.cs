using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Domain.Core.Enums;

namespace App.Domain.Core.Data
{
    public interface ICarRepository
    {
        public int Add(Car car);
        public CarDto? GetCar(string plateNumber, int modelid);
        public int GetProductYearCar(int id);
        public CompanyTypeEnum GetCompanyByCarID(int id);
    }
}
