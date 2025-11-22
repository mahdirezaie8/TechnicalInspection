using App.Domain.Core.Dtos;

namespace App.Domain.Core.Contact.IAppServices
{
    public interface IUserAppService
    {
        public ResultDto<int> CreateUser(CreateUserDto createUserDto);
    }
}
