using GymSystemManagement.Entities;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct = default);
    }
}
