using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystemManagement.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) 
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
             return await _dbContext.Member.AsNoTracking().ToListAsync();
        }

        public async Task<Member?> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _dbContext.Member.FindAsync(Id, ct);
        }
    }
}
