using GymSystemManagement.Context;
using GymSystemManagement.Repositories.Classes;
using GymSystemManagement.Repositories.Interfaces;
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
        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index() 
        {
            var plans = await _planRepository.GetAllPlanAsync();
            return View(plans);
        }

    }
}
