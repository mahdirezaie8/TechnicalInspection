using App.Domain.Core.Dtos;
using App.Domain.Core.Enums;

namespace App.Domain.Core.Contact.IServices
{
    public interface IRequestService
    {
        public ResultDto<bool> CreateRequest(CreateRequestDto createRequestDto, CompanyTypeEnum companyType);
        public ResultDto<bool> UpdateRequest(UpdateRequestDto updateRequestDto, StatusEnum statusEnum);
        public ResultDto<List<ShowRequestDto>> GetAllRequest();
        public ResultDto<UpdateRequestDto> GetInformationByIDForUpdate(int id);
        public ResultDto<List<ShowRequestDto>> GetAllRequestUser(string nationalCode, string plateNumber);
    }
}
