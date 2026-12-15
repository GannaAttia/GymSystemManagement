using GymSystemManagement.Entities;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface IMemberShipRepository :IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(CancellationToken ct, Expression<Func<MemberShip, bool>>? expression = null);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct =default);
    }
}
