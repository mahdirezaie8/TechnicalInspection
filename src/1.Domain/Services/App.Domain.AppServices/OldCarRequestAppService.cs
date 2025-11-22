using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Dtos;

namespace App.Domain.AppServices
{
    public class OldCarRequestAppService: IOldCarRequestAppService
    {
        private readonly IOldCarRequestService _oldCarRequestService;
        public OldCarRequestAppService(IOldCarRequestService oldCarRequestService)
        {
            _oldCarRequestService = oldCarRequestService;
        }
        public ResultDto<int> CreateOldCarRequest(CreateRequestDto createRequestDto)
        {
           return _oldCarRequestService.CreateOldCarRequest(createRequestDto);
        }
    }
}
