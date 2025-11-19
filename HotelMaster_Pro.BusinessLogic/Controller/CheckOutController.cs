using HotelMaster_Pro.BusinessLogic.Exceptions.CheckOutForm;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class CheckOutController
    {
        private readonly CheckOutRepository _checkOutRepository;
        public CheckOutController() { _checkOutRepository = new CheckOutRepository(); }

        public bool CheckBalance(decimal balance)
        {
            if (balance > 0)
            {
                //DialogResult result = MessageBox.Show(
                //    $"Guest has an outstanding balance of ₱{balance:N2}.\n\n" +
                //    "Do you want to proceed with check-out?\n" +
                //    "YES - Proceed with unpaid balance\n" +
                //    "NO - Cancel and process payment first",
                //    "Outstanding Balance",
                //    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                //if (result == DialogResult.No) 
                throw new InvalidBalanceException("Please process payment before check-out.");
                //return true;
            }
            return false;
        }

        public bool CheckDataGrid(DataGridViewRow currentRow)
        {
            if(currentRow == null) throw new InvalidCheckOutRowException("Please select a valid check-out entry!");
             return true; 
        }

        public async Task<DataTable> GetAllCheckOuts()
        {
            try { return await _checkOutRepository.GetAllCheckOuts(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error retrieving check-outs: {ex.Message}");
                throw new Exception($"Error retrieving check-outs: {ex.Message}");
            }
        }

        public async Task<DataTable> GetSearchCheckOuts(string text)
        {
            try { return await _checkOutRepository.GetSearchCheckOuts(text); }
            catch(Exception ex)
            {
                await Logs.LogErrorAsync($"Error searching check-outs: {ex.Message}");
                throw new Exception($"Error searching check-outs: {ex.Message}");
            }
        }

        public async Task<bool> ProcessCheckOut(int selectedReservationId, string guestName, string roomNumber)
        {
            if (MessageBox.Show($"Process check-out for:\n\nGuest: {guestName}\nRoom: {roomNumber}\n\nContinue?", "Confirm Check-Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await _checkOutRepository.ProcessCheckOut(selectedReservationId);
                await Logs.LogTransactionAsync($"Check-Out Processed for ReservationID {selectedReservationId}", true, $"Guest: {guestName}, Room: {roomNumber}");
                return true;
            }
            return false;
        }

        public bool ValidateRow(DataGridViewRow currentRow)
        {
            if (currentRow == null) throw new InvalidOperationException("No row selected.");
            return true;
        }
    }
}
