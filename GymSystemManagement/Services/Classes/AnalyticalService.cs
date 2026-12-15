using GymManagement.ViewModels;
using GymSystemManagement.Repositories.Interfaces;
using GymSystemManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace GymSystemManagement.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _membershipRepository;

        public AnalyticalService(IMemberRepository memberRepository , IMemberShipRepository memberShipRepository,ISessionRepository sessionRepository , ITrainerRepository trainerRepository ,IPlanRepository planRepository )
        {
            _memberRepository = memberRepository;
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _planRepository = planRepository;
            _membershipRepository = memberShipRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticalDataAsync(CancellationToken ct)
        {
            var activePlans = await _planRepository.GetAllAsync(P => P.IsActive);

            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(null, ct),
                TotalTrainers = await _trainerRepository.CountAsync(null, ct),
                ActiveMembers = await _memberRepository.CountAsync(M => M.MemberShipSupcription.Any(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now), ct),
                UpcomingSessions = await _sessionRepository.CountAsync(M => M.StartDate > DateTime.Now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(S => S.EndDate <= DateTime.Now, ct),
                ActivePlans = activePlans.Count()

            };
        }
    }
}
