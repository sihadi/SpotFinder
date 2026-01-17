using Microsoft.AspNetCore.Mvc;
using SpotFinder.Business.DTOs;
using SpotFinder.Business.Services;

namespace SpotFinder.Web.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IParkingService _parkingService;

        public ReservationController(IParkingService parkingService)
        {
            _parkingService = parkingService;
        }

        public async Task<IActionResult> Create()
        {
            var availableSpots = await _parkingService.GetAvailableSpotsAsync();
            ViewBag.AvailableSpots = availableSpots;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateReservationDTO model)
        {
            if (!ModelState.IsValid)
            {
                var availableSpots = await _parkingService.GetAvailableSpotsAsync();
                ViewBag.AvailableSpots = availableSpots;
                return View(model);
            }

            try
            {
                var reservation = await _parkingService.CreateReservationAsync(model);
                TempData["SuccessMessage"] = "Réservation créée avec succès!";
                return RedirectToAction("Payment", "Payment", new { reservationId = reservation.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var availableSpots = await _parkingService.GetAvailableSpotsAsync();
                ViewBag.AvailableSpots = availableSpots;
                return View(model);
            }
        }

        public async Task<IActionResult> List()
        {
            var reservations = await _parkingService.GetActiveReservationsAsync();
            return View(reservations);
        }

        public async Task<IActionResult> Details(int id)
        {
            var reservation = await _parkingService.GetReservationDetailsAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }
            return View(reservation);
        }

        [HttpGet]
        public async Task<IActionResult> CalculatePrice(int spotId, DateTime dateDebut, DateTime dateFin)
        {
            try
            {
                var price = await _parkingService.CalculatePriceAsync(spotId, dateDebut, dateFin);
                return Json(new { success = true, price = price });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _parkingService.CancelReservationAsync(id);
                TempData["SuccessMessage"] = "Réservation annulée avec succès.";
                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Details", new { id });
            }
        }
    }
}