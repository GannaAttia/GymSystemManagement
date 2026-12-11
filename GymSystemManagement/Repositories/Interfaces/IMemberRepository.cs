using GymSystemManagement.Entities;
using GymSystemManagement.ViewModels;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct =default);
        Task<Member?> GetByIdAsync(int Id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
        Task<int> AddAsync(Member member , CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default);
        Task<Member?> GetFirstOrDefault(Expression <Func<Member, bool>>expression, CancellationToken ct = default);
        
    }
}
