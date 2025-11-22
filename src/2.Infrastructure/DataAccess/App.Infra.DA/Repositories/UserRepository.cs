using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.Infra.Db.ApDb;

namespace App.Infra.DA.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext dbContext)
        {
            _context = dbContext;
        }
        public int Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user.Id;
        }
        public UserDto? ExistUser(string nationalcode)
        {
            return _context.Users
                .Where(u => u.NationalCode == nationalcode)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    NationalCode = u.NationalCode,
                }).FirstOrDefault();
        }
    }
}
