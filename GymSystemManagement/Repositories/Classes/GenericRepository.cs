using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymSystemManagement.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext _dbContext;
        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public  async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await _dbContext.Set<TEntity>().AddAsync(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AnyAsync(expression , ct);
        }

        

        public Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Remove(entity);
             return SaveAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().FindAsync(Id , ct);
        }

        public async Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().FirstOrDefaultAsync(expression, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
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
        public async Task<int> CountAsync(Expression<Func<TEntity, bool>> ?exp, CancellationToken ct)
        {
            return exp is null ? await _dbContext.Set<TEntity>().CountAsync(ct) :
                                 await _dbContext.Set<TEntity>().CountAsync(exp, ct);
        }

    }
}
