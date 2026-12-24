using WebApplication2.Enteties;

namespace WebApplication2.Repos.Interfaces
{
    public interface ITrainerRepo
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<bool> ExistsAsync(string email, string phone, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
    }
}