using App.Domain.Core.Data;
using App.Domain.Core.Entities;
using App.Infra.Db.ApDb;

namespace App.Infra.DA.Repositories
{
    public class OldCarRequestRepository: IOldCarRequestRepository
    {
        private readonly AppDbContext _dbContext;
        public OldCarRequestRepository(AppDbContext appDbContext)
        {
            _dbContext = appDbContext;
        }
        public int Add(OldCarRequest request)
        {
            _dbContext.OldCarRequests.Add(request);
            _dbContext.SaveChanges();
            return request.Id;
        }
    }
}
