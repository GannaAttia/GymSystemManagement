using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading.Tasks;

namespace GymSystemManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IAttachmentService _attachment;
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService , IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachment = attachmentService;
        }


        #region Get All Members
            public async Task<IActionResult> Index(string? search,CancellationToken ct)
            {
                var result = await _memberService.GetAllMembersAsync(search,ct);
                ViewData["Search"] = search; 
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
        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel member, CancellationToken ct =default)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }
            var result = await _memberService.AddAsync(member, ct);
            if (!result )
            {
                TempData["ErrorMessage"] = "Failed to create member.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Update
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct )
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member Updated Successfully ";
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int Id , UpdateMemberViewModel updateMember , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(updateMember);
            }
            var result = await _memberService.UpdateMemberAsyn(Id, updateMember, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update member.";
                return RedirectToAction(nameof(updateMember));
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id , CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int Id , CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(Id, ct);
            if(!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Get photo
        [HttpGet]
        public async Task<IActionResult> Picture(int Id , CancellationToken ct = default)
        {
            var photo = await _memberService.GetMemberPhotoAsync(Id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
            var file = _attachment.GetFile(photo, "MembersPhoto");
            if (file is null) return NotFound();
            return File(file.Value.stream , file.Value.ContentType);
            
        }
        #endregion
    }
}
