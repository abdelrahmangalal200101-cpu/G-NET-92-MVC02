using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Members;

namespace WebApplication2.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberAsync(id);
            if(member == null)
            {
                TempData["ErrorMessage"] = "Member Not Foumd";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateMemberViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var affected = await _memberService.CreateMemberAsync(model, ct);

            if (!affected)
            {
                ModelState.AddModelError(string.Empty, "Could not save member. Check age (16+), email, or phone.");
                return View(model);
            }



            TempData["SuccessMessage"] = "Member Created Succefully.";
            return RedirectToAction(nameof(Index));
        }

    }
}
