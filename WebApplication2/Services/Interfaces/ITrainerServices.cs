using WebApplication2.ViewModels.Trainer;

namespace WebApplication2.Services.Interfaces
{
    public interface ITrainerServices
    {
        Task<IEnumerable<TrainerViewModel>> GetTraienrs(CancellationToken ct = default);

        Task<bool> AddTrainer(AddTrainerViewModel model, CancellationToken ct = default);

        Task<TrainerDetailsViewModel> GetTrainer(int id, CancellationToken ct = default);
    }
}
