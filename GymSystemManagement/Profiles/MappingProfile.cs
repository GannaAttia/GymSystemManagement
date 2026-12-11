using AutoMapper;
using GymSystemManagement.Entities;
using GymSystemManagement.ViewModels;

namespace GymSystemManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberDetailsMapping();
            MemberCreateMapping();
            MemberUpdateMapping();
            MemberUpdateReverseMapping();
        }
        private void MemberDetailsMapping()
        {
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));
        }
        private void MemberCreateMapping()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address , opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Country = src.City,
                    Street = src.Street
                }));

        }
        private void MemberUpdateMapping()
        {
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(D => D.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(src => src.Address.Country));
        }
        private void MemberUpdateReverseMapping()
        {
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name , opt => opt.Ignore() )
                .AfterMap((S , D) =>
                {

                    D.Address.BuildingNumber = S.BuildingNumber;
                        D.Address.Street = S.Street;
                        D.Address.Country = S.City;
                        D.UpdatedAt = DateTime.Now;

                });
                
        }
    }
}
