using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Data;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class TransferRoomController
    {
        private readonly TransferRoomRepository _repository;

        public TransferRoomController() { _repository = new TransferRoomRepository(); }

        public async Task<DataTable> GetActiveReservationsForTransfer(int selectedReservationId)
        {
            try { return await _repository.GetActiveReservationsForTransfer(selectedReservationId); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error retrieving active reservations for transfer: {ex.Message}");
                throw new Exception("Error retrieving active reservations for transfer.", ex);
            }
        }

        public async Task<DataTable> GetAvailableRoomsForTransfer(DateTime checkInDate, DateTime checkOutDate, int currentRoomId)
        {
            try { return await _repository.GetAvailableRoomsForTransfer(checkInDate, checkOutDate, currentRoomId); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error retrieving available rooms for transfer: {ex.Message}");
                throw new Exception("Error retrieving available rooms for transfer.", ex);
            }
        }

        public async Task<int> ProcessRoomTransfer(RoomTransferModel transfer, bool applyDowngradeCredit)
        {
            try
            {
                if (!ValidateTransfer(transfer)) return 0;

                return await _repository.ProcessRoomTransfer(transfer, applyDowngradeCredit);
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error processing room transfer: {ex.Message}");
                throw new Exception("Error processing room transfer.", ex);
            }
        }

        private bool ValidateTransfer(RoomTransferModel transfer)
        {
            if (transfer.ReservationId <= 0)
                throw new InvalidOperationException("Invalid reservation selected.");

            if (transfer.NewRoomId <= 0)
                throw new InvalidOperationException("Please select a new room.");

            if (transfer.OldRoomId == transfer.NewRoomId)
                throw new InvalidOperationException("New room cannot be the same as current room.");

            if (transfer.RemainingNights <= 0)
                throw new InvalidOperationException("Cannot transfer a reservation with no remaining nights.");

            if (string.IsNullOrWhiteSpace(transfer.Reason))
                throw new InvalidOperationException("Please provide a reason for the room transfer.");

            return true;
        }

        public string DetermineTransferType(decimal oldRate, decimal newRate)
        {
            if (newRate > oldRate) return "Upgrade";
            else if (newRate < oldRate) return "Downgrade";
            else return "Lateral";
        }
    }
}