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
        [ValidateAntiForgeryToken]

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

        [HttpGet]
        
        public async Task<IActionResult> Edit (int id , CancellationToken ct)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "This Id Is not Defined";
                return RedirectToAction(nameof(Index));
            }

            var member = await _memberService.GetMemberToUpdate(id , ct);

            return View(member);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit (int id , UpdateMemberViewModel model ,  CancellationToken ct)
        {
            if (!ModelState.IsValid) 
            {
                return View(model);
            }

            var result = await _memberService.UpdateMember(id , model , ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Couldnt Update Member");
                return View(model);
            }



            TempData["SuccessMessage"] = "Updated Succefully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet] 

        public async Task<IActionResult> Delete(int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberAsync(id , ct);

            if(member == null)
            {
                TempData["ErrorMessage"] = "This Member Not Found";
                return View(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmation(int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id , ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Succesfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Not Deleted Succesfully";

            }

            return RedirectToAction(nameof(Index));
        }


    }
}
