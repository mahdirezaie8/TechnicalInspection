using App.Domain.Core.Dtos;

namespace App.Domain.Core.Contact.IServices
{
    public interface ICarModelService
    {
        public ResultDto<List<ShowCarModelDto>> GetAllModel();
    }
}
