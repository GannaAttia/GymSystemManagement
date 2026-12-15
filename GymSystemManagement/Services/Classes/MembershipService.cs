using AutoMapper;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Membership;

namespace GymSystemManagement.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IPlanRepository _planRepository;
        public MembershipService(IMemberShipRepository memberShipRepository , IMapper mapper , IGenericRepository<Member> memberRepository , IPlanRepository planRepository)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct)
        {
            var memberships = await _memberShipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);

            var membershipVM = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
            return  membershipVM;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropList(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);

        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropList(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(P => P.IsActive == true , ct );
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel createMemebership, CancellationToken ct)
        {
            if (!await _memberRepository.AnyAsync(M => M.Id == createMemebership.MemberId, ct)) return false;
            var plan = await _planRepository.GetPlanByIdAsync(createMemebership.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;
            var startDate = createMemebership.StartDate ?? DateTime.Now;
            if (startDate < DateTime.Now.Date) return false;
            var LatestEndDate = await _memberShipRepository.GetLatestEndDateAsync(createMemebership.MemberId, DateTime.Now, ct);
            if(LatestEndDate.HasValue && startDate < LatestEndDate.Value)
            {
                startDate = LatestEndDate.Value;
            }
            var membership = new MemberShip()
            {
                MemberId = createMemebership.MemberId,
                PlanId = createMemebership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await _memberShipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct)
        {
            var membership = await _memberShipRepository.GetFirstOrDefault(M => M.Id == membershipId && M.EndDate > DateTime.Now, ct);
             if(membership is null)
            {
                return false;
            }
            if(membership.StartDate > DateTime.Now)
            {
                return await _memberShipRepository.DeleteAsync(membership, ct) > 0;

            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _memberRepository.UpdateAsync(ct)>0;
            }

        }
    }
}
