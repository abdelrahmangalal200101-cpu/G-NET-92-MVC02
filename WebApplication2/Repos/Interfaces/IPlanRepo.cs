using WebApplication2.Enteties;

namespace WebApplication2.Repos.Interfaces
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

        Task<Plan> GetPlanbyId(int id , CancellationToken ct = default);

        Task<int> UpdatedAsync(CancellationToken ct = default);
    }
}
