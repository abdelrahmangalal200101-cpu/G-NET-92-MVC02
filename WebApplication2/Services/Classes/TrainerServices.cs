using AutoMapper;
using WebApplication2.Enteties;
using WebApplication2.Repos.Classes;
using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Trainer;

namespace WebApplication2.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionRepository _sessionRepository;

        public TrainerServices(ITrainerRepository trainerRepository, IMapper mapper , ISessionRepository sessionRepository)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
            _sessionRepository = sessionRepository;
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

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefualt(m => m.Id == id, true, ct: ct);

            if (await _sessionRepository.AnyAsync(s => s.TrainerId == id && s.EndDate > DateTime.Now, ct))
            {
                return false;
            }

            return await _trainerRepository.DeleteMemberAsync(trainer, ct) > 0;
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

        public async Task<TrainerToUpdateViewModel> GetTrainerToUpdate(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefualt(t => t.Id == id, true , ct);

            if (trainer == null)
            {
                return null;
            }

            var trainerToUpdate = _mapper.Map<TrainerToUpdateViewModel>(trainer);

            return trainerToUpdate;
        }

        public async Task<bool> UpdateTrainer(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefualt(m => m.Id == id, true, ct);

            if (trainer == null)
            {
                return false;
            }

            var isDuplicate = await _trainerRepository.AnyAsync(
                m => m.Id != id && (m.Email == model.Email || m.Phone == model.Phone), ct);

            if (isDuplicate)
                return false;

            _mapper.Map(model, trainer);

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }
    }
}
