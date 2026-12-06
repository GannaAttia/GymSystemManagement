using GymSystemManagement.Entities;
using GymSystemManagement.ViewModels;

namespace GymSystemManagement.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int Id , CancellationToken ct = default);
    }
}
