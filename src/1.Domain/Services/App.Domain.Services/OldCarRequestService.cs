using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Domain.Core.Enums;

namespace App.Domain.Services
{
    public class OldCarRequestService: IOldCarRequestService
    {
        private readonly IOldCarRequestRepository _repository;
        public OldCarRequestService(IOldCarRequestRepository oldCarRequestRepository)
        {
            _repository = oldCarRequestRepository;
        }
        public ResultDto<int> CreateOldCarRequest(CreateRequestDto createRequestDto)
        {
            var oldcar = new OldCarRequest
            {
                CarId = createRequestDto.CarId,
                UserId = createRequestDto.UserId,
                CreateAt = DateTime.Now,
                Status = StatusEnum.Rejected,
            };
            var requestid = _repository.Add(oldcar);
            return ResultDto<int>.Success("عمر خودرو شما بیشتر از 5 سال است در این مرکز پذیرش نمیشود.",requestid);
        }
    }
}
