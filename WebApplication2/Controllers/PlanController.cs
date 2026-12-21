using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Classes;
using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Plans;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlans(ct);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id , CancellationToken ct )
        {
            var UpdatedPlan = await _planService.GetUpdatedPlan(id, ct);

            if (UpdatedPlan is null)
            {
                TempData["ErrorMessage"] = "Plan not found or cannot be edited while active memberships exist.";
                return RedirectToAction(nameof(Index));
            }
            return View(UpdatedPlan);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute] int id, PlanEditViewModel UpdatedPlan, CancellationToken ct)
        {

            if (!ModelState.IsValid) return View(UpdatedPlan);

            var isUpdated = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if(!isUpdated)
            {
                TempData["ErrorMessage"] = "Cannot Edit This Plan";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));


        }

        public async Task<IActionResult> ToggleAction(int id , CancellationToken ct)
        {

            var result = await _planService.ToggleAction(id, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Status Not Changed";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Status Changed Successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
