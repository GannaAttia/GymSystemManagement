using Microsoft.AspNetCore.Mvc;

namespace GymSystemManagement.Controllers
{
    public class MembershipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
