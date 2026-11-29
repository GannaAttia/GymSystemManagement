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
    }
}
