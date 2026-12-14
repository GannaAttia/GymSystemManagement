using GymSystemManagement.Entities;
using GymSystemManagement.ViewModels.Plan;

namespace GymSystemManagement.Services.Interfaces
{
    public interface IPlanService
    {
        Task <IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task <EditPlanViewModel?> GetPlanToUpdateAsync(int Id, CancellationToken ct);
        Task<bool> UpdatePlanAsync(int Id , EditPlanViewModel PlanVM , CancellationToken ct);
        Task<bool> TogglePlanStatusAsync(int Id, CancellationToken ct);
    }
}
