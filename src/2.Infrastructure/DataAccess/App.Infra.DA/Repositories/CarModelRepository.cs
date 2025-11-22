using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Infra.Db.ApDb;

namespace App.Infra.DA.Repositories
{
    public class CarModelRepository: ICarModelRepository
    {
        private readonly AppDbContext _dbContext;
        public CarModelRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public List<ShowCarModelDto> GetAllModel()
        {
            return _dbContext.CarModels.Select(x => new ShowCarModelDto
            {
                Id = x.Id,
                Model=x.Model,
                CompanyType = x.CompanyType,
            }).ToList();
        }
    }
}
