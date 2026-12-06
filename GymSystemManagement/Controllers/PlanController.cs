using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Classes;
using GymSystemManagement.Repositories.Interfaces;
using GymSystemManagement.Services.Classes;
using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Printing;

namespace GymSystemManagement.Controllers
{
    public class PlanController :Controller 
    {
        // depend on abstraction not Imp
        // but still there is a problem it's tight coupled 
        //private readonly IPlanRepository _planRepository = new PlanRepository(); 


        // DI
        //private readonly IPlanRepository _planRepository;
        //private readonly IMemberShipRepository _membershipRepository;
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public IActionResult IndexTest()
        {
            return View();
        }

        #region  GetAll
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansVM = await _planService.GetAllPlanAsync(ct);

            return View(plansVM);
        }

        #endregion

        #region Edit 
        [HttpGet]
        public async Task <IActionResult> Edit (int Id , CancellationToken ct)
        {
            var planVM = await _planService.GetPlanToUpdateAsync(Id, ct);
            if(planVM is null)
            {
                TempData["ErrorMessage"] = " This Plan Cannot Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
            }

            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays

            };


            return View(planVM);
        }
        [HttpPost]
        public async Task<IActionResult>Edit(int Id , EditPlanViewModel editPlanView,CancellationToken ct)
        {

            if (!ModelState.IsValid) return View(editPlanView);
            var result = await _planService.UpdatePlanAsync(Id, editPlanView, ct);
            if (result) {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                // ModelError
                ModelState.AddModelError(string.Empty, "Failed to Update Plan , Try again Later");

                return View(editPlanView);
            }
            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.Now, ct);
            if (hasActiveMembership)
            {
                return RedirectToAction(nameof(Index));
            }

            // Update
            // Manual Mapping 
            //Update Local 
            planDb.Price = editPlanView.Price;
            planDb.Description = editPlanView.Description;
            planDb.DurationDays = editPlanView.DurationDays;
            planDb.UpdatedAt = DateTime.Now;

        }
        #endregion

        #region ToggleStatus
        public async Task< IActionResult> ToggelStatus(int Id , CancellationToken ct = default)
            {
            var result = await _planService.TogglePlanStatusAsync(Id, ct);
            if(result) TempData["SuccessMessage"] = "Plan Status Chhanged Successfully";
            else TempData["ErrorMessage"] = "Failed to Change Plan Status";
                return RedirectToAction(nameof(Index));
            }

            // ModelError
            ModelState.AddModelError(string.Empty ,"Failed to Update Plan , Try again Later" );

            return View(editPlanView);

        }
        #endregion

    }
}
