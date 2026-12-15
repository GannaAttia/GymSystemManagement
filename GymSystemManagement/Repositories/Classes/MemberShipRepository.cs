using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip> ,IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberShipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(CancellationToken ct, Expression<Func<MemberShip, bool>>? expression = null)
        {
            return expression is null ?
                await _dbContext.MemberShip.Include(Member => Member.Member).Include(PageActionEndpointConventionBuilder => PageActionEndpointConventionBuilder.Plan).ToListAsync(ct)
                :
                await _dbContext.MemberShip.Include(M => M.Member).Include(P => P.Plan).Where(expression).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct)
        {
            return await _dbContext.MemberShip.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M =>(DateTime?)M.EndDate , ct);
        }
    }
}
