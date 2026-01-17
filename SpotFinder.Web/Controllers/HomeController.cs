using Microsoft.AspNetCore.Mvc;
using SpotFinder.Business.Services;
using System.Diagnostics;

namespace SpotFinder.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IParkingService _parkingService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IParkingService parkingService, ILogger<HomeController> logger)
        {
            _parkingService = parkingService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = await _parkingService.GetDashboardDataAsync();
            return View(dashboard);
        }

        public async Task<IActionResult> ParkingMap()
        {
            var spots = await _parkingService.GetAllSpotsAsync();
            return View(spots);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}