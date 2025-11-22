using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Dtos;

namespace App.Domain.AppServices
{
    public class UserAppService: IUserAppService
    {
        private readonly IUserService _userService;
        public UserAppService(IUserService userService)
        {
            _userService = userService;
        }
        public ResultDto<int> CreateUser(CreateUserDto createUserDto)
        {
            return _userService.CreateUser(createUserDto);
        }
    }
}
