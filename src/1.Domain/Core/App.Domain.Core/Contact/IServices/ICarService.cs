using App.Domain.Core.Dtos;
using App.Domain.Core.Enums;

namespace App.Domain.Core.Contact.IServices
{
    public interface ICarService
    {
        public ResultDto<int> CreateCar(CreateCarDto createCarDto);
        public int GetProductYearCar(int id);
        public CompanyTypeEnum GetCompanyByCarID(int id);
    }
}
