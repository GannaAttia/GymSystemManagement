using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymSystemManagement.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        #region Get All Trainers
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        #endregion

        #region Get Trainer Details
        [HttpGet]
        public async Task<IActionResult> Details(int Id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetails(Id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }

        #endregion

        #region Create Trainer
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainer, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(createTrainer);
            }
            var trainer = await _trainerService.AddAsync(createTrainer, ct);
            if (!trainer)
            {
                TempData["ErrorMessage"] = "Failed to create trainer.";
                return View(createTrainer);
            }
            TempData["SuccessMessage"] = "Trainer created successfully.";
            return RedirectToAction("Index");
        }
        #endregion

        #region Edit Trainer
        [HttpGet]
        public async Task<IActionResult> Edit(int Id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerToUpdate(Id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, TrainerToUpdateViewModel trainerViewModel, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(trainerViewModel);
            }

            var result = await _trainerService.UpdateAsync(Id, trainerViewModel, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to Update ";
                return View(trainerViewModel);
            }
            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Trainer
        [HttpGet]
        public async Task<IActionResult> Delete(int Id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetails(Id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int Id, CancellationToken ct)
        {
            var result = await _trainerService.DeleteAsync(Id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete trainer.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
