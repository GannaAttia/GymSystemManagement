using GymSystemManagement.Entities;
using GymSystemManagement.ViewModels;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface IMemberRepository :IGenericRepository<Member>
    {
        Task<string?> GetPhoto(int memberId, CancellationToken ct);
        
    }
}
