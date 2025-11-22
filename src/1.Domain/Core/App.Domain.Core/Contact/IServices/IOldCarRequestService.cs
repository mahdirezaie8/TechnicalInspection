using App.Domain.Core.Dtos;

namespace App.Domain.Core.Contact.IServices
{
    public interface IOldCarRequestService
    {
        public ResultDto<int> CreateOldCarRequest(CreateRequestDto createRequestDto);
    }
}
