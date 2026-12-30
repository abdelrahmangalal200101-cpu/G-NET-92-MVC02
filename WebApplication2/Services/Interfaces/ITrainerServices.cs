using WebApplication2.ViewModels.Trainer;

namespace WebApplication2.Services.Interfaces
{
    public interface ITrainerServices
    {
        Task<IEnumerable<TrainerViewModel>> GetTraienrs(CancellationToken ct = default);

        Task<bool> AddTrainer(AddTrainerViewModel model, CancellationToken ct = default);

        Task<TrainerDetailsViewModel> GetTrainer(int id, CancellationToken ct = default);

        Task<TrainerToUpdateViewModel> GetTrainerToUpdate(int id , CancellationToken ct = default);

        Task<bool> UpdateTrainer(int id , TrainerToUpdateViewModel model, CancellationToken ct = default);

        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);

    }
}
