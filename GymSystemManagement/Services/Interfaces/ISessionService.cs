using GymSystemManagement.ViewModels.Session;

namespace GymSystemManagement.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetByIdAsync(int Id, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetForEditAsync(int Id  ,CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainerDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<bool> UpdateAsync(int Id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<bool> DeleteAsync(int Id, CancellationToken ct = default);
    }
}
