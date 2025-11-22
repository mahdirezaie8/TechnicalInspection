using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Infra.Db.ApDb;

namespace App.Infra.DA.Repositories
{
    public class OperatoreRepository: IOperatoreRepository  
    {
        private readonly AppDbContext _appDbContext;
        public OperatoreRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public int Add(Operator noperator)
        {
            _appDbContext.Operators.Add(noperator);
            _appDbContext.SaveChanges();
            return noperator.Id;
        }
        public OperatorDto? GetOperator(string username,string password)
        {
            return _appDbContext.Operators
                .Where(o => o.Username == username 
                && password == o.Password).Select(o=>new OperatorDto
                {
                    Id = o.Id,
                    IsActive = o.IsActive,
                    Username = o.Username,
                }).FirstOrDefault();
        }
        public bool ExistOperatorByUsername(string username)
        {
            return _appDbContext.Operators.Any(o=>o.Username == username);
        }
    }
}
