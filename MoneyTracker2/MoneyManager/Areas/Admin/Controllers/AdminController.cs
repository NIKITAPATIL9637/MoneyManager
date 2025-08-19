using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyManager.Core.Contracts;

namespace MoneyManager.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IHomeService homeService;

        public AdminController(IHomeService _homeService)
        {
            homeService = _homeService;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
