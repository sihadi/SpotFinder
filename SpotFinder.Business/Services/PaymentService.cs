using SpotFinder.Business.DTOs;
using SpotFinder.Data.Models;
using SpotFinder.Data.Repositories;

namespace SpotFinder.Business.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepository<Payment> _paymentRepository;
        private readonly IReservationRepository _reservationRepository;

        public PaymentService(IRepository<Payment> paymentRepository,
            IReservationRepository reservationRepository)
        {
            _paymentRepository = paymentRepository;
            _reservationRepository = reservationRepository;
        }

        public async Task<PaymentDetailsDTO> ProcessPaymentAsync(ProcessPaymentDTO paymentDto)
        {
            var reservation = await _reservationRepository.GetByIdAsync(paymentDto.ReservationId);
            if (reservation == null)
                throw new Exception("Réservation introuvable");

            // Simuler le traitement du paiement
            var isSuccess = await SimulatePaymentProcessingAsync(paymentDto);

            var payment = new Payment
            {
                ReservationId = paymentDto.ReservationId,
                Montant = reservation.MontantTotal,
                Methode = paymentDto.Methode,
                Status = isSuccess ? PaymentStatus.Valide : PaymentStatus.Echoue,
                TransactionId = isSuccess ? Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper() : null,
                DatePaiement = DateTime.Now
            };

            await _paymentRepository.AddAsync(payment);

            return new PaymentDetailsDTO
            {
                Id = payment.Id,
                Montant = payment.Montant,
                Methode = payment.Methode.ToString(),
                Status = payment.Status.ToString(),
                DatePaiement = payment.DatePaiement,
                TransactionId = payment.TransactionId
            };
        }

        public async Task<bool> ValidatePaymentAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null) return false;

            return payment.Status == PaymentStatus.Valide;
        }

        private async Task<bool> SimulatePaymentProcessingAsync(ProcessPaymentDTO paymentDto)
        {
            await Task.Delay(1000); // Simuler le délai de traitement

            // Pour la démo, toujours réussir sauf si CVV = "000"
            if (paymentDto.Methode == PaymentMethod.CarteBancaire &&
                paymentDto.CarteBancaireCVV == "000")
            {
                return false;
            }

            return true;
        }
    }
}