using SpotFinder.Business.DTOs;

namespace SpotFinder.Business.Services
{
    public interface IPaymentService
    {
        Task<PaymentDetailsDTO> ProcessPaymentAsync(ProcessPaymentDTO paymentDto);
        Task<bool> ValidatePaymentAsync(int paymentId);
    }
}