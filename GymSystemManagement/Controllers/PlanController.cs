using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Classes;
using GymSystemManagement.Repositories.Interfaces;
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

        #region Edit 
        [HttpGet]
        public async Task <IActionResult> Edit (int Id , CancellationToken ct)
        {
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

        }
        #endregion

    }
}
