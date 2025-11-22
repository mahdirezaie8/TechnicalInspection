using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;

namespace App.Domain.Services
{
    public class UserService: IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public ResultDto<int> CreateUser(CreateUserDto createUserDto)
        {
            var user=_userRepository.ExistUser(createUserDto.NationalCode);
            if(user == null)
            {
                if (createUserDto.NationalCode.Count() == 10 && createUserDto.PhoneNumber.Count() == 11)
                {
                    var newuser = new User
                    {
                        NationalCode = createUserDto.NationalCode,
                        Address = createUserDto.Address,
                        FullName = createUserDto.FullName,
                        PhoneNumber = createUserDto.PhoneNumber,
                    };
                    var id = _userRepository.Add(newuser);
                    return ResultDto<int>.Success("یوزر جدید ثبت شد.", id);
                }
                else
                    return ResultDto<int>.Failure("لطفا فیلد هارو درست پر کنید.");
            }
            else
            {
                if (user.FullName == createUserDto.FullName)
                {
                    return ResultDto<int>.Success("اطلاعات وارد شده درست میباشد.", user.Id);
                }
                else
                    return ResultDto<int>.Failure("اطلاعات وارد شده غلط است.");
            }
        }
    }
}
