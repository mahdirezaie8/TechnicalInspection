using App.Domain.Core.Dtos;

namespace App.Domain.Core.Contact.IServices
{
    public interface IUserService
    {
        public ResultDto<int> CreateUser(CreateUserDto createUserDto);
    }
}
