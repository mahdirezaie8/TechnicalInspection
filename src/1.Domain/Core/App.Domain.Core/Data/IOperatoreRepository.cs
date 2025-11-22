using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;

namespace App.Domain.Core.Data
{
    public interface IOperatoreRepository
    {
        public int Add(Operator noperator);
        public OperatorDto? GetOperator(string username, string password);
        public bool ExistOperatorByUsername(string username);
    }
}
