using GymSystemManagement.Entities;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync( Expression<Func<MemberShip , bool>> condition, CancellationToken ct);
    }
}
