using AutoMapper;
using WebApplication2.Enteties;
using WebApplication2.ViewModels.Plans;
using WebApplication2.ViewModels.Trainers;

namespace WebApplication2.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Plan, PlanIndexViewModel>();
            CreateMap<Trainer, TrainerIndexViewModel>();
            CreateMap<CreateTrainerViewModel, Address>();
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address, o => o.MapFrom(s => s));
        }
    }
}