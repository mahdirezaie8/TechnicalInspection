using App.Domain.Core.Dtos;
using App.Domain.Core.Enums;

namespace App.Domain.Core.Contact.IAppServices
{
    public interface ICarAppService
    {
        public ResultDto<int> CreateCar(CreateCarDto createCarDto);
        public int GetProductYearCar(int id);
        public CompanyTypeEnum GetCompanyByCarID(int id);
    }
}
