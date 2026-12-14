using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult IndexTest()
        {
            return View();
        }

        #region GetAll
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansVM = await _planService.GetAllPlanAsync(ct);
            return View(plansVM);
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int Id, CancellationToken ct)
        {
            var planVM = await _planService.GetPlanToUpdateAsync(Id, ct);
            if (planVM is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditPlanViewModel editPlanView, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(editPlanView);

            var result = await _planService.UpdatePlanAsync(Id, editPlanView, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed to Update Plan, Try again Later");
            return View(editPlanView);
        }
        #endregion

        #region ToggleStatus
        public async Task<IActionResult> ToggelStatus(int Id, CancellationToken ct = default)
        {
            var result = await _planService.TogglePlanStatusAsync(Id, ct);
            if (result) TempData["SuccessMessage"] = "Plan Status Changed Successfully";
            else TempData["ErrorMessage"] = "Failed to Change Plan Status";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}