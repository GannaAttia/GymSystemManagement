using GymSystemManagement.Entities;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetllWithTrainerAsync(CancellationToken ct);
        Task<Session?> GetByIdWithTrainerAsync(int Id,CancellationToken ct);
        Task<bool> TrainerHasFutureSessionAsync(int trainerId, CancellationToken ct);
    }
}
