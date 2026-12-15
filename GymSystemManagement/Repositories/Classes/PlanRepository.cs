using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>,IPlanRepository
    {
        // GymDbContext is Abstraction by default so no need of Interface here 
        private readonly GymDbContext _gymDbContext; 
        public PlanRepository(GymDbContext gymDbContext):base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? expression, CancellationToken ct = default)
        {
            return expression is null? 
                 await _gymDbContext.Plan.AsNoTracking().ToListAsync(ct)
                 :
                 await _gymDbContext.Plan.AsNoTracking().Where(expression).ToListAsync(ct);
        }
        public async  Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _gymDbContext.Plan.FindAsync([ Id ], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _gymDbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
