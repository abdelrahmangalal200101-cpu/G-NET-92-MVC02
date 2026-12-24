using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Trainers;

namespace WebApplication2.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _service;
        public TrainerController(ITrainerService service) => _service = service;

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _service.GetAllAsync(ct));

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            if (!await _service.CreateAsync(model, ct))
            {
                ModelState.AddModelError("", "Email or phone already exists");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer Created";
            return RedirectToAction(nameof(Index));
        }
    }
}