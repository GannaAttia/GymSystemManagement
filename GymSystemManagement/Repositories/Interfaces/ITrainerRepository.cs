using GymSystemManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerById(int Id, CancellationToken ct = default);
        Task<bool> AnyAsync (Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);

        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task <Trainer?> GetFirstOrDefault (Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
        Task<int> DeleteAsyc(Trainer trainer, CancellationToken ct = default);


    }
}
