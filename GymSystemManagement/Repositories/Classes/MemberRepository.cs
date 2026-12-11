using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Member.Add(member);
            return await SaveAsync(ct);
        }

        

        public async Task<Member?> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _dbContext.Member.FindAsync(Id, ct);
        }

        public Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        {
            return _dbContext.Member.AnyAsync(expression, ct);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Member.AsNoTracking().ToListAsync();
        }

        public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Member.FirstOrDefaultAsync(expression, ct);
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

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            return await SaveAsync(ct);
        }

        public Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Member.Remove(member);
            return SaveAsync(ct);
        }
    }
}
