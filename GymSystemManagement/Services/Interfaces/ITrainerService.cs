using GymSystemManagement.ViewModels.Trainers;
using GymSystemManagement.ViewModels;

namespace GymSystemManagement.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetTrainerDetails(int Id ,CancellationToken ct = default);
        Task<bool> AddAsync(CreateTrainerViewModel trainerViewModel,CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdate(int Id , CancellationToken ct = default);
        Task<bool> UpdateAsync(int Id ,TrainerToUpdateViewModel trainerViewModel , CancellationToken ct = default);
        Task<bool> DeleteAsync(int Id , CancellationToken ct = default);

    }
}
