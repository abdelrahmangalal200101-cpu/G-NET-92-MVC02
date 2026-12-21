using WebApplication2.ViewModels.Plans;

namespace WebApplication2.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanIndexViewModel>> GetAllPlans(CancellationToken ct = default);

        Task<PlanEditViewModel> GetUpdatedPlan(int id, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int id, PlanEditViewModel updatedPlan, CancellationToken ct = default);

        Task<bool> ToggleAction(int id, CancellationToken ct = default);
    }
}
