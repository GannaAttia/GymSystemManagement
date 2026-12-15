using AutoMapper;
using GymSystemManagement.Entities;
using GymSystemManagement.ViewModels.Member;
using GymSystemManagement.ViewModels.Membership;
using GymSystemManagement.ViewModels.Session;
using GymSystemManagement.ViewModels.Trainer;

namespace GymSystemManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            MembershipMapping();
            SessionMapping();

        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Country = src.City,
                    Street = src.Street
                }));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(D => D.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(src => src.Address.Country));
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
        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>().ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(s => $"{s.Address.BuildingNumber}, {s.Address.Street}, {s.Address.Country}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    Country = S.City
                }));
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

        private void MembershipMapping()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name));
            CreateMap<Member , MemberSelectListViewModel>();
            CreateMap<Plan ,PlanSelectListViewModel>();
        }
        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(d => d.TrainerName, o => o.MapFrom(S => S.Trainer.Name));
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<UpdateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
        }
    }
}
