using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member> , IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<string?> GetPhoto(int memberId, CancellationToken ct)
        {
            return _dbContext.Member.AsNoTracking().Where(s => s.Id == memberId).Select(M=>M.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
