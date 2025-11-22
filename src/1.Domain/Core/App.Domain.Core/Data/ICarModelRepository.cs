using App.Domain.Core.Dtos;

namespace App.Domain.Core.Data
{
    public interface ICarModelRepository
    {
        public List<ShowCarModelDto> GetAllModel();
    }
}
