using AutoMapper;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Trainers;

namespace WebApplication2.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepo _repo;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerIndexViewModel>> GetAllAsync(CancellationToken ct = default)
            => _mapper.Map<IEnumerable<TrainerIndexViewModel>>(await _repo.GetAllAsync(ct));

        public async Task<bool> CreateAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _repo.ExistsAsync(model.Email, model.Phone, ct)) return false;
            var trainer = _mapper.Map<Trainer>(model);
            return await _repo.AddAsync(trainer, ct) > 0;
        }
    }
}