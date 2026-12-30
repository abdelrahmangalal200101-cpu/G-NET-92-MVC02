using AutoMapper;
using WebApplication2.Enteties;
using WebApplication2.ViewModels.Members;
using WebApplication2.ViewModels.Trainer;

namespace WebApplication2.Profiles
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            MappingMember();
            MappingTrainer();
        }

        private void MappingMember()
        {
            CreateMap<Member, MemberViewModel>().ForMember(des => des.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MembersDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} -{src.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberShips.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate,
                    o => o.MapFrom(s => s.MemberShips.Any()
                        ? s.MemberShips.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate,
                    o => o.MapFrom(s => s.MemberShips.Any()
                        ? s.MemberShips.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());


            CreateMap<CreateMemberViewModel, Member>().ForMember(des => des.Address, opt => opt.MapFrom(src => new Address()
            {
                BuildingNumber = src.BuildingNumber,
                City = src.City,
                Street = src.Street,
            }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(des => des.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(des => des.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(des => des.Name, opt => opt.Ignore())
                .AfterMap((src, des) =>
                {
                    des.Address.BuildingNumber = src.BuildingNumber;
                    des.Address.City = src.City;
                    des.Address.Street = src.Street;
                    des.UpdatedAt = DateTime.Now;
                });
                
        }

        private void MappingTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>().ForMember(des => des.Specialities, opt => opt.MapFrom(src => src.Specialities.ToString()));
            CreateMap<AddTrainerViewModel , Trainer>().ForMember(des => des.Address , opt => opt.MapFrom(src => new Address()
            {
                BuildingNumber = src.BuildingNumber,
                City = src.City,
                Street = src.Street,
            })).ForMember(des => des.HireDate , opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Today)));

            CreateMap<Trainer, TrainerDetailsViewModel>().ForMember(des => des.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} -  {src.Address.City} - {src.Address.Street}"))
                .ForMember(des => des.Date, opt => opt.MapFrom(src => src.DateOfBirth));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(des => des.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(des => des.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<TrainerToUpdateViewModel , Trainer>()
                .ForMember(des => des.Name, opt => opt.Ignore())
                .AfterMap((src, des) =>
                {
                    des.Address.BuildingNumber = src.BuildingNumber;
                    des.Address.City = src.City;
                    des.Address.Street = src.Street;
                    des.UpdatedAt = DateTime.Now;
                });

        }
    }
}
