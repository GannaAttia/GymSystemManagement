using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels;

namespace GymSystemManagement.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            var memberVM = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });

            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int Id, CancellationToken ct = default)
        {
            var member = await  _memberRepository.GetByIdAsync(Id, ct);
            if (member is null) return null;
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth =  member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}"
            };
            return memberVM;
        }
    }
}
