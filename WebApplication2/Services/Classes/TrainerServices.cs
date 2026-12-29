using AutoMapper;
using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Trainer;

namespace WebApplication2.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerServices(ITrainerRepository trainerRepository , IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetTraienrs(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            var trainersViewModel = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

            return trainersViewModel;
        }
    }
}
