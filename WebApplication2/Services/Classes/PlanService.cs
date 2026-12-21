using WebApplication2.Repos.Classes;
using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Plans;

namespace WebApplication2.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepo _planRepo;
        private readonly IMemberShipRepo _memberShipRepo;

        public PlanService(IPlanRepo planRepo , IMemberShipRepo memberShipRepo)
        {
            _planRepo = planRepo;
            _memberShipRepo = memberShipRepo;
        }
        public async Task<IEnumerable<PlanIndexViewModel>> GetAllPlans(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(ct);

            var plansviewmodel = plans.Select(p => new PlanIndexViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive,
            });

            return plansviewmodel;
        }

        public async Task<PlanEditViewModel> GetUpdatedPlan(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                return null;
            }
            
            var plan = await _planRepo.GetPlanbyId(id , ct);

            if (plan is null || !plan.IsActive)
            {
                return null;
            }

            var hasActiveMembership = await _memberShipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
            {
                return null;
            }

            var UpdatedPlan = new PlanEditViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };

            return UpdatedPlan;
        }

        public async Task<bool> UpdatePlanAsync(int id, PlanEditViewModel updatedPlan, CancellationToken ct = default)
        {

            if (id <= 0)
            {
                return false;
            }

            var plan = await _planRepo.GetPlanbyId(id, ct);


            if (plan is null || !plan.IsActive)
            {
                return false;
            }

            var hasActiveMembership = await _memberShipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
            {
                return false;
            }

            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;

            var isUpadted = await _planRepo.UpdatedAsync(ct); 

            if(isUpadted == 0)
            {
                return false;
            }

            return true;

        }

        public async Task<bool> ToggleAction(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanbyId(id, ct);

            if (plan is null)
            {
                return false;
            }

            var hasActiveMembership = await _memberShipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;

            var result = await _planRepo.UpdatedAsync(ct);

            if(result == 0)
            {
                return false;
            }
            return true;
 
        }
    }
}