using App.Domain.Core.Dtos;

namespace App.Domain.Core.Contact.IAppServices
{
    public interface IOldCarRequestAppService
    {
        public ResultDto<int> CreateOldCarRequest(CreateRequestDto createRequestDto);
    }
}
