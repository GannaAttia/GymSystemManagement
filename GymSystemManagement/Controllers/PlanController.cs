using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Classes;
using GymSystemManagement.Repositories.Interfaces;
<<<<<<< HEAD
using GymSystemManagement.Services.Classes;
using GymSystemManagement.Services.Interfaces;
=======
>>>>>>> Assignment03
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
<<<<<<< HEAD
        //private readonly IPlanRepository _planRepository;
        //private readonly IMemberShipRepository _membershipRepository;
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        #region  GetAll
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansVM = await _planService.GetAllPlanAsync(ct);
            
            return View(plansVM);
        }

        #endregion
=======
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository , IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = memberShipRepository;
        }
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index() 
        {
            var plans = await _planRepository.GetAllPlanAsync();
            var planVM = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive

            });
            return View(planVM);
        }
>>>>>>> Assignment03

        #region Edit 
        [HttpGet]
        public async Task <IActionResult> Edit (int Id , CancellationToken ct)
        {
<<<<<<< HEAD
            var planVM = await _planService.GetPlanToUpdateAsync(Id, ct);
            if(planVM is null)
            {
                TempData["ErrorMessage"] = " This Plan Cannot Be Updated";
                return RedirectToAction(nameof(Index));
            }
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
            
=======
            if(Id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }
            var plan =await _planRepository.GetPlanByIdAsync(Id, ct);
            if (plan == null)
            {
                return  RedirectToAction(nameof(Index));
            }
            if (!plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            // Active Membership
            var hasActiveMembership =  await _membershipRepository.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.Now, ct);
            if (hasActiveMembership)
            {
                return RedirectToAction(nameof(Index));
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
            var planDb = await _planRepository.GetPlanByIdAsync(Id);
            if (Id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }
            if (planDb == null)
            {
                return RedirectToAction(nameof(Index));
            }
            if (!planDb.IsActive)
            {
                return RedirectToAction(nameof(Index));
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

            // Update on DB-> SaveChanges ->DbContext

             var result =await _planRepository.UpdateAsync(ct);

            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }

            // ModelError
            ModelState.AddModelError(string.Empty ,"Failed to Update Plan , Try again Later" );

            return View(editPlanView);
>>>>>>> Assignment03

        }
        #endregion

<<<<<<< HEAD
        #region ToggleStatus
        public async Task< IActionResult> ToggelStatus(int Id , CancellationToken ct = default)
        {
            var result = await _planService.TogglePlanStatusAsync(Id, ct);
            if(result) TempData["SuccessMessage"] = "Plan Status Chhanged Successfully";
            else TempData["ErrorMessage"] = "Failed to Change Plan Status";
            return RedirectToAction(nameof(Index));
        }
        #endregion
=======
>>>>>>> Assignment03
    }
}
