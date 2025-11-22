using App.Domain.Core.Dtos;

namespace App.Domain.Core.Contact.IAppServices
{
    public interface ICarModelAppService
    {
        public ResultDto<List<ShowCarModelDto>> GetAllModel();
    }
}
