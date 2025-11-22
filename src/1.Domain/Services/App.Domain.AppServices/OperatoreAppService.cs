using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Dtos;

namespace App.Domain.AppServices
{
    public class OperatoreAppService:IOperatoreAppService
    {
        private readonly IOperatoreService operatoreService;
        public OperatoreAppService(IOperatoreService operatore)
        {
            operatoreService = operatore;
        }
        public ResultDto<OperatorDto> Login(string username, string password)
        {
            return operatoreService.Login(username, password);
        }
        public ResultDto<bool> Register(OperatoreRegister operatoreRegister)
        {
            return operatoreService.Register(operatoreRegister);
        }
    }
}
