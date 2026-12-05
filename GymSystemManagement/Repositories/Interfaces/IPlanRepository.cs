using GymSystemManagement.Entities;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int Id , CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
