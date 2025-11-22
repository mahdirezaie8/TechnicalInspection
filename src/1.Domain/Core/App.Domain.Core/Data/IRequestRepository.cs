using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Domain.Core.Enums;

namespace App.Domain.Core.Data
{
    public interface IRequestRepository
    {
        public int Add(Request request);
        public RequestDto? ExistRequest(int UserId, int CarId);
        public void Update(int requestid, StatusEnum statusEnum);
        public int CountApprovedRequests(DateTime dateTime, CompanyTypeEnum companyTypeEnum);
        public bool ExistApprovedRequestUser(int userId, int carid);
        public List<ShowRequestDto> GetAllRequest();
        public UpdateRequestDto? GetInformationByIDForUpdate(int id);
        public List<ShowRequestDto> GetAllRequestUser(string nationalCode, string plateNumber);
    }
}
