using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Domain.Core.Enums;

namespace App.Domain.Services
{
    public class CarService:ICarService
    {
        private readonly ICarRepository _carRepository;
        public CarService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }
        public ResultDto<int> CreateCar(CreateCarDto createCarDto)
        {
            if (!string.IsNullOrEmpty(createCarDto.PlateNumber))
            {
                var car = _carRepository.GetCar(createCarDto.PlateNumber,createCarDto.carModelId);
                if (car == null)
                {
                    var newcar = new Car
                    {
                        PlateNumber = createCarDto.PlateNumber,
                        ProductionYear = createCarDto.ProductionYear,
                        carModelId = createCarDto.carModelId,
                        UserId = createCarDto.UserId,
                    };
                    var carid = _carRepository.Add(newcar);
                    return ResultDto<int>.Success("create car is success", carid);
                }
                else
                {
                    if (createCarDto.UserId == car.UserId)
                    {
                        return ResultDto<int>.Success("car is exist", car.Id);
                    }
                    else
                        return ResultDto<int>.Failure("information is not true");
                }
            }
            else
                return ResultDto<int>.Failure("please fill the fild");
        }
        public int GetProductYearCar(int id)
        {
            return _carRepository.GetProductYearCar(id);
        }
        public CompanyTypeEnum GetCompanyByCarID(int id)
        {
            return _carRepository.GetCompanyByCarID(id);
        }
    }
}
