using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services.Interfaces;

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
    }
}
