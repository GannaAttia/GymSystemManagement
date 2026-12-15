using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Membership;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace GymSystemManagement.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }


        #region Get All Membersgips
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipAsync(ct);
            return View(memberships);
        }
        #endregion

        #region Create Membership
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {

            await LoadDropdownsAsync(ct);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMemberShip,CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(createMemberShip, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Cannot Cretae Membership");
                
            }
            await LoadDropdownsAsync(ct);
            return View(createMemberShip);
        }
        private async Task LoadDropdownsAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropList(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropList(ct), "Id", "Name");
        }
        #endregion
        #region Cancel 
        [HttpPost]
        public async Task<IActionResult> Cancel(int Id , CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(Id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Canceled";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Cancel this Membership";
            }
                return RedirectToAction(nameof(Index)); 
        }
        #endregion
    }
}
