using GymSystemManagement.Entities;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface IPlanRepository :IGenericRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan , bool>>? expression ,CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int Id , CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
