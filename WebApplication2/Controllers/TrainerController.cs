using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Trainer;

namespace WebApplication2.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerServices _trainerServices;

        public TrainerController(ITrainerServices trainerServices)
        {
            _trainerServices = trainerServices;
        }
        public async Task<IActionResult> Index()
        {
            var trainers = await _trainerServices.GetTraienrs();

            return View(trainers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(AddTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _trainerServices.AddTrainer(model , ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Could not save Trainer. Check age (16+), email, or phone.");
                return View(model);
            }
            else
            {

                TempData["SuccessMessage"] = "Created Succefully!";
                return RedirectToAction(nameof(Index));
            }

                
        }

        [HttpGet]

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            if(id  <= 0 )
            {
                TempData["ErrorMessage"] = "Cant Find The Id";
                return RedirectToAction(nameof(Index));
            }

            var trainer = await _trainerServices.GetTrainer(id, ct);

            return View(trainer);



        }
    }
}
