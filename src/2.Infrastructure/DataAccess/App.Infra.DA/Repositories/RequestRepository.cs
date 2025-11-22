using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Domain.Core.Enums;
using App.Infra.Db.ApDb;
using Microsoft.EntityFrameworkCore;

namespace App.Infra.DA.Repositories
{
    public class RequestRepository : IRequestRepository
    {
        private readonly AppDbContext _dbContext;
        public RequestRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public int Add(Request request)
        {
            _dbContext.Requests.Add(request);
            _dbContext.SaveChanges();
            return request.Id;
        }
        public RequestDto? ExistRequest(int UserId, int CarId)
        {
            return _dbContext.Requests
                .Where(r => r.UserId == UserId && r.CarId == CarId && r.Status == StatusEnum.Approved)
                .OrderByDescending(r => r.CreateAt)
                .Select(r => new RequestDto
                {
                    UserId = r.UserId,
                    CarId = r.CarId,
                    Status = r.Status,
                    Id = r.Id,
                    CreateAt = r.CreateAt,
                }).FirstOrDefault();
        }
        public void Update(int requestid, StatusEnum statusEnum)
        {
            _dbContext.Requests
                .Where(r => r.Id == requestid)
                .ExecuteUpdate(setter => setter
                .SetProperty(r => r.Status, statusEnum));
        }
        public int CountApprovedRequests(DateTime dateTime, CompanyTypeEnum companyTypeEnum)
        {
            return _dbContext.Requests
                .Include(r => r.Car)
                .Where(r => r.Status == StatusEnum.Approved
                && r.CreateAt.Date == dateTime.Date
                && r.Car.CarModel.CompanyType == companyTypeEnum).Count();
        }
        public bool ExistApprovedRequestUser(int userId, int carid)
        {
            var thisyear = DateTime.Now.Year;
            return _dbContext.Requests
                .Any(r => r.UserId == userId
                && r.CarId == carid
                && r.Status == StatusEnum.Approved
                && thisyear - r.CreateAt.Year ==0);
        }
        public List<ShowRequestDto> GetAllRequest()
        {
            return _dbContext.Requests
                .Select(r => new ShowRequestDto
                {
                    Id = r.Id,
                    CompanyType = r.Car.CarModel.CompanyType,
                    Model = r.Car.CarModel.Model,
                    Username = r.User.FullName,
                    CreateAt = r.CreateAt,
                    Status = r.Status,
                    NationalCode=r.User.NationalCode,
                    PlateNumber=r.Car.PlateNumber,
                }).ToList();
        }
        public UpdateRequestDto? GetInformationByIDForUpdate(int id)
        {
            return _dbContext.Requests
                .Where(r => r.Id == id).Select(r => new UpdateRequestDto
                {
                    requestid = r.Id,
                    UserId = r.UserId,
                    CarId = r.CarId,
                    CompanyTypeEnum = r.Car.CarModel.CompanyType,
                    DateTime = r.CreateAt,
                }).FirstOrDefault();
        }
        public List<ShowRequestDto> GetAllRequestUser(string nationalCode, string plateNumber)
        {
            return _dbContext.Requests
                .Where(r=>r.User.NationalCode==nationalCode
                &&r.Car.PlateNumber==plateNumber)
                .Select(r=>new ShowRequestDto
                {
                    Id = r.Id,
                    PlateNumber=r.Car.PlateNumber,
                    CompanyType=r.Car.CarModel.CompanyType,
                    Model=r.Car.CarModel.Model,
                    CreateAt=r.CreateAt,
                    NationalCode=r.User.NationalCode,
                    Status=r.Status,
                    Username=r.User.FullName,
                }).ToList();
        }
    }
}

