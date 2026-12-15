using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>,ITrainerRepository
    {
        private readonly GymDbContext _dbContext;
        public TrainerRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            await _dbContext.AddAsync(trainer, ct);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Trainer.AnyAsync(expression, ct);
        }

        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainer.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Trainer.FirstOrDefaultAsync(expression, ct);
        }

        public async Task<Trainer?> GetTrainerById(int Id, CancellationToken ct = default)
        {
            return await _dbContext.Trainer.FindAsync([Id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<int> DeleteAsyc(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainer.Remove(trainer);
            return await SaveAsync(ct);
        }
    }
}
