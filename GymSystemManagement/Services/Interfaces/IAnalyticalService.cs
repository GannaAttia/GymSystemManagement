using GymManagement.ViewModels;

namespace GymSystemManagement.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticsViewModel> GetAnalyticalDataAsync(CancellationToken ct);
    }
}
