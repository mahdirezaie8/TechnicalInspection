using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;

namespace App.Domain.Core.Data
{
    public interface IUserRepository
    {
        public int Add(User user);
        public UserDto? ExistUser(string nationalcode);
    }
}
