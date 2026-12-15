using GymSystemManagement.Entities;
using GymSystemManagement.ViewModels.Member;
using System.Linq.Expressions;

namespace GymSystemManagement.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(string?search ,CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int Id , CancellationToken ct = default);
        Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int Id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsyn(int Id, UpdateMemberViewModel updateMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int Id, CancellationToken ct = default);
        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct);
    }
}
