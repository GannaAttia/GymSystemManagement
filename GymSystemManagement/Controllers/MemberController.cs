using GymSystemManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading.Tasks;

namespace GymSystemManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }


        #region Get All Members
            public async Task<IActionResult> Index(CancellationToken ct)
            {
                var result = await _memberService.GetAllMembersAsync(ct);
                
                return View(result);
            }

        #endregion

        #region  Get Member Details
            public async Task<IActionResult> Details(int id, CancellationToken ct)
            {
                var result = await _memberService.GetMemberDetailsAsync(id, ct);
                if (result == null)
                {
                    TempData["ErrorMessage"] = "Member not found.";
                    return RedirectToAction("Index");
            }
                return View(result);
        }
        #endregion
    }
}
