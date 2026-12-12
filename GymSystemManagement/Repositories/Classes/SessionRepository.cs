using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _dbContext;
        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
      
        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Session.AnyAsync(expression, ct);
        }
    }
}
