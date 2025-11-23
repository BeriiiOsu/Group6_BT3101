using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class PaymentController
    {
        private readonly PaymentRepository _paymentRepository;
        public PaymentController()
        {
            _paymentRepository = new PaymentRepository();
        }
        public async Task<bool> ProcessPayment(int billingId, decimal amount, string method, Cursor cursor)
        {
            try { return await _paymentRepository.ProcessPayment(billingId, amount, method, cursor); }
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
        public async Task<bool> ProcessMultiplePayment(List<BillingPaymentItem> items, string paymentMethod, Cursor cursor)
        {
            try { return await _paymentRepository.ProcessMultiplePayment(items, paymentMethod, cursor); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error processing multiple payments: {ex.Message}");
                throw new Exception($"Error processing multiple payments: {ex.Message}");
            }
        }
    }
}
