using WebApplication2.ViewModels.Trainers;

namespace WebApplication2.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerIndexViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<bool> CreateAsync(CreateTrainerViewModel model, CancellationToken ct = default);
    }
}
