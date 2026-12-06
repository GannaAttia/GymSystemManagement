using GymSystemManagement.Entities;

namespace GymSystemManagement.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct);
        Task<Member?> GetByIdAsync(int Id, CancellationToken ct = default);

    }
}
