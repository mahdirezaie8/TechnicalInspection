using App.Domain.Core.Entities;

namespace App.Domain.Core.Data
{
    public interface IOldCarRequestRepository
    {
        public int Add(OldCarRequest request);
    }
}
