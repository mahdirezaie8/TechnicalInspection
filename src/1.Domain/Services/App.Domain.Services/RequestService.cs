using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Domain.Core.Enums;

namespace App.Domain.Services
{
    public class RequestService : IRequestService
    {
        private readonly IRequestRepository _repository;
        public RequestService(IRequestRepository requestRepository)
        {
            _repository = requestRepository;
        }
        public int Create(CreateRequestDto createRequestDto)
        {
            var newrequest = new Request
            {
                CarId = createRequestDto.CarId,
                UserId = createRequestDto.UserId,
                CreateAt = createRequestDto.CreateAt,
                Status = StatusEnum.Pending,
            };
            return _repository.Add(newrequest);
        }
        public ResultDto<bool> CreateRequest(CreateRequestDto createRequestDto, CompanyTypeEnum companyType)
        {
            DayOfWeek today = createRequestDto.CreateAt.DayOfWeek;
            int dayNumber = (int)today;
            dayNumber = (dayNumber + 1) % 7;
            bool isEvenWeekDay = dayNumber % 2 == 0;

            var request = _repository.ExistRequest(createRequestDto.UserId, createRequestDto.CarId);
            if (request == null)
            {
                if (companyType == CompanyTypeEnum.IranKhodro && isEvenWeekDay == true)
                {
                    var requestid = Create(createRequestDto);
                    return ResultDto<bool>.Success("نوبت شما با موفقیت ثبت شد لطفا تا تایید آن صبر کنید.");
                }
                else if (companyType == CompanyTypeEnum.Saipa && isEvenWeekDay == false)
                {
                    var requestid = Create(createRequestDto);
                    return ResultDto<bool>.Success("نوبت شما با موفقیت ثبت شد لطفا تا تایید آن صبر کنید.");
                }
                else
                {
                    return ResultDto<bool>.Failure("ایرانخودرو در روز های زوج و سایپا در روز های فرد میتوانند ثبت نام کنند.");
                }

            }
            else
            {
                var datenow = DateTime.Now.Year;
                var requestDate = request.CreateAt.Year;
                if (datenow - requestDate >= 1)
                {
                    if (companyType == CompanyTypeEnum.IranKhodro && isEvenWeekDay == true)
                    {
                        var requestid = Create(createRequestDto);
                        return ResultDto<bool>.Success("نوبت شما با موفقیت ثبت شد لطفا تا تایید آن صبر کنید.");
                    }
                    else if (companyType == CompanyTypeEnum.Saipa && isEvenWeekDay == false)
                    {
                        var requestid = Create(createRequestDto);
                        return ResultDto<bool>.Success("نوبت شما با موفقیت ثبت شد لطفا تا تایید آن صبر کنید.");
                    }
                    else
                    {
                        return ResultDto<bool>.Failure("ایرانخودرو در روز های زوج و سایپا در روز های فرد میتوانند ثبت نام کنند.");
                    }
                }
                else
                    return ResultDto<bool>.Failure("با این شماره پلاک در یک سال گذشته خودرو شما معاینه فنی شده است.");
            }
        }
        public ResultDto<bool> UpdateRequest(UpdateRequestDto updateRequestDto,StatusEnum statusEnum)
        {
            if(statusEnum==StatusEnum.Approved)
            {
                var existaprove = _repository.ExistApprovedRequestUser(updateRequestDto.UserId, updateRequestDto.CarId);
                if (existaprove == false)
                {
                    var countrequest = _repository.CountApprovedRequests(updateRequestDto.DateTime, updateRequestDto.CompanyTypeEnum);
                    if (updateRequestDto.CompanyTypeEnum == CompanyTypeEnum.IranKhodro && countrequest <= 15)
                    {
                        _repository.Update(updateRequestDto.requestid, statusEnum);
                        return ResultDto<bool>.Success("آپدیت با موفقیت انجام شد.");
                    }
                    else if (updateRequestDto.CompanyTypeEnum == CompanyTypeEnum.Saipa && countrequest <= 10)
                    {
                        _repository.Update(updateRequestDto.requestid, statusEnum);
                        return ResultDto<bool>.Success("آپدیت با موفقیت انجام شد.");
                    }
                    else
                    {
                        return ResultDto<bool>.Failure("تعداد نوبت این مدل خودرو در این روز به حداکثر خود رسیده است.");
                    }
                }
                else
                    return ResultDto<bool>.Failure("این خودرو نمیتواند تایید شود.");
            }
            else
            {
                _repository.Update(updateRequestDto.requestid, statusEnum);
                return ResultDto<bool>.Success("آپدیت با موفقیت انجام شد.");
            }
          
        }
        public ResultDto<List<ShowRequestDto>> GetAllRequest()
        {
            var requests=_repository.GetAllRequest();
            if (requests.Count > 1)
            {
                return ResultDto<List<ShowRequestDto>>.Success("success", requests);
            }
            else
                return ResultDto<List<ShowRequestDto>>.Failure("request is null");
        }
        public ResultDto<UpdateRequestDto> GetInformationByIDForUpdate(int id)
        {
            var information=_repository.GetInformationByIDForUpdate(id);
            if(information == null)
            {
                return ResultDto<UpdateRequestDto>.Failure("request not fount");
            }
            else
                return ResultDto<UpdateRequestDto>.Success("success",information);
        }
        public ResultDto<List<ShowRequestDto>> GetAllRequestUser(string nationalCode, string plateNumber)
        {
            bool isvalid=plateNumber.Any(char.IsDigit)&&plateNumber.Any(char.IsLetter);
            if (nationalCode.Count()==10&&isvalid)
            {
                var request = _repository.GetAllRequestUser(nationalCode, plateNumber);
                if (request.Count > 0)
                {
                    return ResultDto<List<ShowRequestDto>>.Success("success", request);
                }
                else
                {
                    return ResultDto<List<ShowRequestDto>>.Failure("شما با این شماره پلاک ثبت نام معاینه فنی ندارید.");
                }
            }
          else
            {
                return ResultDto<List<ShowRequestDto>>.Failure("لطفا اطلاعات رو درست پر کنید.");
            }
        }
    }
}
