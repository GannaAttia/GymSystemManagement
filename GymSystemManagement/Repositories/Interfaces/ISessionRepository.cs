using GymSystemManagement.Entities;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken ct = default);
    }
}
