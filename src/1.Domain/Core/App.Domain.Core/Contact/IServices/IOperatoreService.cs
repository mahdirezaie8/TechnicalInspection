using App.Domain.Core.Data;
using App.Domain.Core.Dtos;

namespace App.Domain.Core.Contact.IServices
{
    public interface IOperatoreService
    {
        public ResultDto<OperatorDto> Login(string username, string password);
        public ResultDto<bool> Register(OperatoreRegister operatoreRegister);
    }
}
