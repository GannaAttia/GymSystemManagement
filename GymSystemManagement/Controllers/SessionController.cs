using Azure.Core;
using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace GymSystemManagement.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        #region Get All Sessions
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _sessionService.GetAllAsync(ct);
            return View(result);
        }
        #endregion
        #region Details 
        public async Task<IActionResult> Details(int Id , CancellationToken ct)
        {
            var session = await _sessionService.GetByIdAsync(Id, ct);
            if (session is null) return null;
            return View(session);
        }


        #endregion
        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadTrainerAsync(ct);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create (CreateSessionViewModel createSession , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainerAsync(ct);
                return View(createSession);
            }
            if(! await _sessionService.CreateAsync(createSession , ct))
            {
                TempData["ErrorMessage"] = "Failed to Schedule session";
                await LoadTrainerAsync(ct);
                return View(createSession);
            }
            TempData["SuccessMessage"] = "Session Scheduled successfully";
            return RedirectToAction(nameof(Index));

        }

        private async Task LoadTrainerAsync(CancellationToken ct)
        {
            var trainers = await _sessionService.GetTrainerDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
        #endregion
        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int Id , CancellationToken ct)
        {
            var session = await _sessionService.GetForEditAsync(Id, ct);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found , Cannot be Edited";
                return RedirectToAction(nameof(Index));
            }
            await LoadTrainerAsync(ct);
            return View(session);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int Id , UpdateSessionViewModel updateSession , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainerAsync(ct);
                return View(updateSession);

            }
            if(! await _sessionService.UpdateAsync(Id,updateSession ,ct))
            {
                TempData["ErrorMessage"] = "Failed to Update the session";
                await LoadTrainerAsync(ct);
                return View(updateSession);
            }
            TempData["SuccessMessage"] = "Session Updated Successfully ";
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int Id , CancellationToken ct)
        {
            var session = await _sessionService.GetByIdAsync(Id, ct);
            if (session is null) return null;
            if(session.Status != "Upcoming")
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be deleted";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int Id , CancellationToken ct)
        {
            if (await _sessionService.DeleteAsync(Id , ct))
            {
                TempData["SuccesseMessage"] = "Session Deleted Successfully!";

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Delete Session!";

            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
