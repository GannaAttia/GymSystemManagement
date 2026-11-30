using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystemManagement.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        // GymDbContext is Abstraction by default so no need of Interface here 
        private readonly GymDbContext _gymDbContext; 
        public PlanRepository(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct = default)
        => await _gymDbContext.Plan.AsNoTracking().ToListAsync(ct);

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
