using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Classes
{
    public class SessionRepository :GenericRepository<Session>,ISessionRepository 
    {
        private readonly GymDbContext _dbContext;
        public SessionRepository(GymDbContext dbContext) :base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int Id ,CancellationToken ct)
        {
            return await _dbContext.Session.Include(S => S.Trainer).FirstOrDefaultAsync(S => S.Id == Id);
        }

        public async Task<IEnumerable<Session>> GetllWithTrainerAsync(CancellationToken ct)
        {
            return await _dbContext.Session.AsNoTracking().Include(S => S.Trainer).OrderBy(S => S.StartDate).ToListAsync(ct);
        }

        public async Task<bool> TrainerHasFutureSessionAsync(int trainerId, CancellationToken ct)
        {
            return await _dbContext.Session.AnyAsync(S => S.TrainerId == trainerId && S.StartDate > DateTime.Now);
        }

    }
}
