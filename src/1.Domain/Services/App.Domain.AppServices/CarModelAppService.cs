using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Dtos;

namespace App.Domain.AppServices
{
    public class CarModelAppService: ICarModelAppService
    {
        private readonly ICarModelService modelService;
        public CarModelAppService(ICarModelService ModelService)
        {
            modelService=ModelService;
        }
        public ResultDto<List<ShowCarModelDto>> GetAllModel()
        {
            return modelService.GetAllModel();
        }
    }
}
