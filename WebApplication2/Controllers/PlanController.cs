using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Repos.Classes;
using WebApplication2.Repos.Interfaces;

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
            return View(plans);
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

            return View(plan);


        }
    }
}
