using GymSystemManagement.ViewModels.Membership;

namespace GymSystemManagement.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropList(CancellationToken ct);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropList(CancellationToken ct);
        Task<bool> CreateMembershipAsync(CreateMemberShipViewModel createMemebership, CancellationToken ct);
        Task<bool> CancelMembershipAsync(int membershipId,CancellationToken ct);
    }
}
