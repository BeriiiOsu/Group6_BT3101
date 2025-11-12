using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class PaymentController
    {
        private readonly PaymentRepository _paymentRepository;
        public PaymentController()
        {
            _paymentRepository = new PaymentRepository();
        }
        public async Task<bool> ProcessPayment(int billingId, decimal amount, string method)
        {
            try { return await _paymentRepository.ProcessPayment(billingId, amount, method); }
            catch(Exception ex)
            {
                await Logs.LogErrorAsync($"Error processing payment for Billing ID {billingId}: {ex.Message}");
                throw new Exception($"Error processing payment for Billing ID {billingId}: {ex.Message}");
            }
        }

        public bool ValidatePayment(decimal amount, decimal numAmountToPay, decimal numPaymentReceived)
        {
            if(numAmountToPay <= 0) throw new ArgumentException("Amount to pay must be greater than zero.");
            if(numPaymentReceived < numAmountToPay) throw new ArgumentException("Payment received is insufficient for the amount to be paid.");
            return true;
        }
    }
}
