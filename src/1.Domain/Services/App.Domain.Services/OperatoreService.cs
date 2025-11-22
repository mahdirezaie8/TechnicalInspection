using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Data;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;

namespace App.Domain.Services
{
    public class OperatoreService : IOperatoreService
    {
        private readonly IOperatoreRepository _operatoreRepository;
        public OperatoreService(IOperatoreRepository operatoreRepository)
        {
            _operatoreRepository = operatoreRepository;
        }
        public ResultDto<OperatorDto> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
            {
                return ResultDto<OperatorDto>.Failure("لطفا فیلد هارا پر کنید.");
            }
            else
            {
                var op = _operatoreRepository.GetOperator(username, password);
                if (op == null)
                {
                    return ResultDto<OperatorDto>.Failure("یوزر پیدا نشد");
                }
                else
                {
                    if (op.IsActive == true)
                    {
                        return ResultDto<OperatorDto>.Success("لاگین با موفقیت انجام شد.", op);
                    }
                    else
                    {
                        return ResultDto<OperatorDto>.Failure("این اکانت غیر فعال است");
                    }
                }
            }
        }
        public ResultDto<bool> Register(OperatoreRegister operatoreRegister)
        {
            if (string.IsNullOrEmpty(operatoreRegister.FullName)
                && string.IsNullOrEmpty(operatoreRegister.Username)
                && string.IsNullOrEmpty(operatoreRegister.Password))
            {
                return ResultDto<bool>.Failure("فیلد هارو کامل پر کنید.");
            }
            else
            {
                if (operatoreRegister.Username.Count() > 6 && operatoreRegister.Password.Count() > 6)
                {
                    var existuser = _operatoreRepository.ExistOperatorByUsername(operatoreRegister.Username);
                    if (existuser)
                    {
                        return ResultDto<bool>.Failure("این یوزرنیم توسط شخص دیگری انتخاب شده است.");
                    }
                    else
                    {
                        var newop = new Operator
                        {
                            FullName = operatoreRegister.FullName,
                            Username = operatoreRegister.Username,
                            Password = operatoreRegister.Password,
                        };
                        var opid = _operatoreRepository.Add(newop);
                        return ResultDto<bool>.Success("ثبت نام با موفقیت انجام شد.");
                    }
                }
                else
                {
                    return ResultDto<bool>.Failure("تعداد کاراکتر های پسوورد و یوزرنیم بیشتر از 6 تا باشد.");
                }
            }
        }
    }
}
