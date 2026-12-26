using AutoMapper;
using WebApplication2.Enteties;
using WebApplication2.ViewModels.Members;

namespace WebApplication2.Profiles
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            MappingMember();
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
        }
    }
}
