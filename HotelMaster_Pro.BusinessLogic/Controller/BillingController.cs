using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class BillingController
    {
        private readonly BillingRepository _billingRepository;
        public BillingController()
        {
            _billingRepository = new BillingRepository();
        }
        public async Task<DataTable> GetAllActiveReservations()
        {
            try { return await _billingRepository.GetAllActiveReservations(); }
            catch (Exception ex) 
            { 
                await Logs.LogErrorAsync("Error retrieving active reservations: " + ex.Message);
                throw new Exception("Error retrieving active reservations: " + ex.Message);
            }
        }

        public async Task<DataTable> GetAllAvailableReservation()
        {
            try { return await _billingRepository.GetAllAvailableReservation(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving available reservations for billing: " + ex.Message);
                throw new Exception("Error retrieving available reservations for billing: " + ex.Message);
            }
        }

        public async Task<DataTable> GetBillingItems(int reservationId)
        {
            try { return await _billingRepository.GetBillingItems(reservationId); }
            catch(Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving billing items: " + ex.Message);
                throw new Exception("Error retrieving billing items: " + ex.Message);
            }
        }

        public void GetBillings()
        {
            throw new NotImplementedException();
        }

        public async Task<DataTable> GetPaymentHistory(int reservationId)
        {
            try { return await _billingRepository.GetPaymentHistory(reservationId); }
            catch(Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving payment history: " + ex.Message);
                throw new Exception("Error retrieving payment history: " + ex.Message);
            }
        }

        public async Task<DataTable> GetReservationDetails(int reservationId)
        {
            try { return await _billingRepository.GetReservationDetails(reservationId); }
            catch(Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving reservation details: " + ex.Message);
                throw new Exception("Error retrieving reservation details: " + ex.Message);
            }
        }

        public bool ValidateReservationId(int reservationId)
        {
            if(reservationId <= 0) throw new InvalidOperationException("Invalid reservation ID.");
            return true;
        }

        public bool ValidteRow(DataGridViewRow currentRow)
        {
            if(currentRow == null) throw new InvalidOperationException("Please select a reservation to proceed.");
            return true;
        }
    }
}
