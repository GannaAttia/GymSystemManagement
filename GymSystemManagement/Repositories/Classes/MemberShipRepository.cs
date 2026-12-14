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
        
    }
}
