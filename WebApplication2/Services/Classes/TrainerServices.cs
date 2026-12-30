using AutoMapper;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Trainer;

namespace WebApplication2.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerServices(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> AddTrainer(AddTrainerViewModel model, CancellationToken ct = default)
        {
            if (model == null)
                return false;

            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - model.DateOfBirth.Year;
            if (model.DateOfBirth > today.AddYears(-age)) age--;

            if (age < 16)
                return false;

            var isDuplicated = await _trainerRepository.AnyAsync(t => t.Email == model.Email || t.Phone == model.Phone, ct);

            if(isDuplicated)
                return false;

            var traienr = _mapper.Map<Trainer>(model);

            return await _trainerRepository.Add(traienr, ct) > 0;




        }

        public async Task<IEnumerable<TrainerViewModel>> GetTraienrs(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            var trainersViewModel = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

            return trainersViewModel;
        }

        public async Task<TrainerDetailsViewModel> GetTrainer(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefualt(t => t.Id == id , ct : ct);

            if(trainer == null)
            {
                return null;
            }

            var trainerViewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);

            return trainerViewModel;
        }
    }
}
