using Microsoft.AspNetCore.Mvc;
using SpotFinder.Business.DTOs;
using SpotFinder.Business.Services;

namespace SpotFinder.Web.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IParkingService _parkingService;
        private readonly IPaymentService _paymentService;

        public PaymentController(IParkingService parkingService, IPaymentService paymentService)
        {
            _parkingService = parkingService;
            _paymentService = paymentService;
        }

        public async Task<IActionResult> Payment(int reservationId)
        {
            var reservation = await _parkingService.GetReservationDetailsAsync(reservationId);
            if (reservation == null)
            {
                return NotFound();
            }
            return View(reservation);
        }

        [HttpPost]
        public async Task<IActionResult> Process(ProcessPaymentDTO model)
        {
            if (!ModelState.IsValid)
            {
                var reservation = await _parkingService.GetReservationDetailsAsync(model.ReservationId);
                return View("Payment", reservation);
            }

            try
            {
                var payment = await _paymentService.ProcessPaymentAsync(model);
                TempData["SuccessMessage"] = "Paiement effectué avec succès!";
                return RedirectToAction("Details", "Reservation", new { id = model.ReservationId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var reservation = await _parkingService.GetReservationDetailsAsync(model.ReservationId);
                return View("Payment", reservation);
            }
        }
    }
}