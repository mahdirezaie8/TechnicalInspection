using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Dtos;
using App.Domain.Core.Enums;

namespace App.Domain.AppServices
{
    public class RequestAppService:IRequestAppService
    {
        private readonly IRequestService _requestService;
        public RequestAppService(IRequestService requestService)
        {
            _requestService = requestService;
        }
        public ResultDto<bool> CreateRequest(CreateRequestDto createRequestDto, CompanyTypeEnum companyType)
        {
            return _requestService.CreateRequest(createRequestDto,companyType);
        }

        public ResultDto<bool> UpdateRequest(UpdateRequestDto updateRequestDto, StatusEnum statusEnum)
        {
            return _requestService.UpdateRequest(updateRequestDto,statusEnum);
        }
        public ResultDto<List<ShowRequestDto>> GetAllRequest()
        {
        return _requestService.GetAllRequest();
        }
        public ResultDto<UpdateRequestDto> GetInformationByIDForUpdate(int id)
        {
            return _requestService.GetInformationByIDForUpdate(id);
        }
        public ResultDto<List<ShowRequestDto>> GetAllRequestUser(string nationalCode, string plateNumber)
        {
            return _requestService.GetAllRequestUser(nationalCode, plateNumber);
        }
    }
}
