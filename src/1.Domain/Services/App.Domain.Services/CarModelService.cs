using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Data;
using App.Domain.Core.Dtos;

namespace App.Domain.Services
{
    public class CarModelService: ICarModelService
    {
        private readonly ICarModelRepository _carModel;
        public CarModelService(ICarModelRepository carModel)
        {
            _carModel = carModel;
        }
        public ResultDto<List<ShowCarModelDto>> GetAllModel()
        {
          var models= _carModel.GetAllModel();
            if (models.Count > 0)
            {
                return ResultDto<List<ShowCarModelDto>>.Success("success", models);
            }
            else
                return ResultDto<List<ShowCarModelDto>>.Failure("model not found");
        }
    }
}
