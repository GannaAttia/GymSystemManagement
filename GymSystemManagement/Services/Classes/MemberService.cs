using AutoMapper;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Member;
using System.Linq.Expressions;

namespace GymSystemManagement.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;   
        private readonly IGenericRepository<MemberShip> _memberShipRepository;
        private readonly IAttachmentService _attachmentService;
        
        public MemberService(IMemberRepository memberRepository , IMapper mapper , IGenericRepository<MemberShip> memberShip , IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShip;
            _attachmentService = attachmentService;
        }

        
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(string?search,CancellationToken ct = default)
        {
            Expression<Func<Member, bool>>? filter = string.IsNullOrEmpty(search) ? null :
                M => M.Name.Contains(search) || M.Phone.Contains(search);

            var members = await _memberRepository.GetAllAsync(ct);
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
            
            var memberVM = _mapper.Map<MemberDetailsViewModel>(member);
            return memberVM;
        }
        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
           if( await _memberRepository.AnyAsync(M => M.Email == createMember.Email))
                return false;
            
           if(await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone))
                return false;

            using var stream = createMember.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UploadAsync(stream ,createMember.PhotoFile.FileName ,"MembersPhoto", ct );

            var member = _mapper.Map<Member>(createMember);
            member.Photo = photo;
            
            var result = await _memberRepository.AddAsync(member, ct) > 0;
            if(result == false)
            {
                _attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result ;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int Id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefault(M => M.Id == Id, ct: ct);
            if (member == null) return null;
            var memberVM = _mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;
        }

        public async Task<bool> UpdateMemberAsyn(int Id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefault(M => M.Id == Id, ct: ct);
            if (member is null) return false;
            if(await _memberRepository.AnyAsync(M =>M.Email == updateMember.Email && M.Id != Id))
                return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != Id))
                return false;
            // Update
            _mapper.Map(updateMember, member);
            var result = await _memberRepository.UpdateAsync(ct);
            return result > 0;
        }
        public async Task<bool> DeleteMemberAsync(int Id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefault(M => M.Id == Id, ct: ct);
            if (member is null) return false;
            var hasMembership = await _memberShipRepository.AnyAsync(d => d.MemberId == Id && d.EndDate > DateTime.Now , ct:ct);
            if (hasMembership) return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;
            if(result && member.Photo is not null)
            {
                _attachmentService.Delete(member.Photo , "MembersPhoto");
            }
            return result ;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct)
        {
            return await _memberRepository.GetPhoto(memberId, ct);
        }
    }
}   
