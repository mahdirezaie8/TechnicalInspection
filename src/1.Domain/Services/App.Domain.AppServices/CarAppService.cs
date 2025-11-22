using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Dtos;
using App.Domain.Core.Enums;

namespace App.Domain.AppServices
{
    public class CarAppService:ICarAppService
    {
        private readonly ICarService _carService;
        public CarAppService(ICarService carService)
        {
            _carService = carService;
        }
        public ResultDto<int> CreateCar(CreateCarDto createCarDto)
        {
            return _carService.CreateCar(createCarDto);
        }
        public int GetProductYearCar(int id)
        {
            return _carService.GetProductYearCar(id);
        }
        public CompanyTypeEnum GetCompanyByCarID(int id)
        {
            return _carService.GetCompanyByCarID(id);
        }
    }
}
