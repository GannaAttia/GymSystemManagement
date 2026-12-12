using AutoMapper;
using GymSystemManagement.ViewModels.Trainers;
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
            TrainerGetAllMapping();
            TrainerCreateMapping();
            TrainerUpdateMapping();
        }
        private void MemberDetailsMapping()
        {
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));
        }
        private void MemberCreateMapping()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(src => new Address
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
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {

                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Street = S.Street;
                    D.Address.Country = S.City;
                    D.UpdatedAt = DateTime.Now;

                });

        }

        private void TrainerGetAllMapping()
        {
            CreateMap<Trainer, TrainerViewModel>().ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(s => $"{s.Address.BuildingNumber}, {s.Address.Street}, {s.Address.Country}"));


        }
        private void TrainerCreateMapping()
        {
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    Country = S.City
                }));
        }
        private void TrainerUpdateMapping()
        {
            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())   
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Street = S.Street;
                    D.Address.Country = S.City;
                    D.UpdatedAt = DateTime.UtcNow;   
                });
        }
    }
}
