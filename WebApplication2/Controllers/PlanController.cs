using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Classes;
using WebApplication2.Repos.Interfaces;
using WebApplication2.ViewModels.Plans;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {

        private IPlanRepo _planrepo;
        private readonly IMemberShipRepo _membershipRepo;

        public PlanController( IPlanRepo planRepo , IMemberShipRepo membershipRepo)
        {
            _planrepo = planRepo;
            _membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planrepo.GetAllAsync();

            var PlanViewModel = plans.Select(p => new PlanIndexViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive,

            });
            return View(PlanViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id , CancellationToken ct )
        {
            if (id <= 0) 
            {
                return NotFound();
            };

            var plan = await _planrepo.GetPlanbyId(id, ct);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "This Plan Is Not Here Actually";
                return RedirectToAction(nameof(Index));
            }

            if (!plan.IsActive)
            {
                return BadRequest();
            }

            var hasActiveMembership = await _membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
            {
                return BadRequest();
            }

            var UpdatedPlan = new PlanEditViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };

            return View(UpdatedPlan);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute] int id, PlanEditViewModel UpdatedPlan, CancellationToken ct)
        {

            if (!ModelState.IsValid) return View(UpdatedPlan);

            if (id <= 0)
            {
                TempData["ErrorMessage"] = "This Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            var plan = await _planrepo.GetPlanbyId(id, ct);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "This Plan Is Not Here Actually";
                return RedirectToAction(nameof(Index));
            }

            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Cannot Edit This Plan";
                 return  RedirectToAction(nameof(Index));
            }

            var hasActiveMembership = await _membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
            {
                TempData["ErrorMessage"] = "Cannot Edit This Plan";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Price = UpdatedPlan.Price;

            var isUpadted = await _planrepo.UpdatedAsync(ct);

            if(isUpadted > 0)
            {
                TempData["SuccessMessage"] = "Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Update!";
                return RedirectToAction(nameof(Index));
            }




            

        }
    }
}
