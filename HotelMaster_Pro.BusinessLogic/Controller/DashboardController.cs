using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class DashboardController
    {
        private readonly DashboardRepository _dashboardRepository;
        public DashboardController() { _dashboardRepository = new DashboardRepository(); }

        public async Task<DataTable> GetAvailableRooms()
        {
            try { return await _dashboardRepository.GetAvailableRooms(); }
            catch (Exception ex) 
            { 
                await Logs.LogErrorAsync($"Error retrieving available rooms: {ex.Message}");
                throw new Exception($"Error in GetAvailableRooms: {ex.Message}", ex); 
            }
        }

        public async Task<DataTable> GetAvailableRoomsForDate(DateTime selectedDate)
        {
            try { return await _dashboardRepository.GetAvailableRoomsForDate(selectedDate); }
            catch (Exception ex) 
            {
                await Logs.LogErrorAsync($"Error retrieving available rooms for date: {ex.Message}");
                throw new Exception($"Error in GetAvailableRoomsForDate: {ex.Message}", ex);
            }
        }

        public async Task<object> GetGuestCount()
        {
            try { return await _dashboardRepository.GetGuestCount(); }
            catch (Exception ex) 
            { 
                await Logs.LogErrorAsync($"Error retrieving guest count: {ex.Message}");
                throw new Exception($"Error in GetGuestCount: {ex.Message}", ex);
            }
        }

        public async Task<object> GetPendingReservationsCount()
        {
            try { return await _dashboardRepository.GetPendingReservationsCount(); }
            catch (Exception ex) 
            {
                await Logs.LogErrorAsync($"Error retrieving pending reservations count: {ex.Message}");
                throw new Exception($"Error in GetPendingReservationsCount: {ex.Message}", ex); 
            }
        }

        public async Task<object> GetTodayCheckInsCount()
        {
            try { return await _dashboardRepository.GetTodayCheckInsCount(); }
            catch (Exception ex) 
            {
                await Logs.LogErrorAsync($"Error retrieving today's check-ins count: {ex.Message}");
                throw new Exception($"Error in GetTodayCheckInsCount: {ex.Message}", ex); 
            }
        }

        public async Task<object> GetTodayCheckOutsCount()
        {
            try { return await _dashboardRepository.GetTodayCheckOutsCount(); }
            catch (Exception ex) 
            {
                await Logs.LogErrorAsync($"Error retrieving today's check-outs count: {ex.Message}");
                throw new Exception($"Error in GetTodayCheckOutsCount: {ex.Message}", ex); 
            }
        }

        public async Task<DataTable> LoadOccupiedRoomsForDate(DateTime selectedDate)
        {
            try { return await _dashboardRepository.LoadOccupiedRoomsForDate(selectedDate); }
            catch (Exception ex) 
            {
                await Logs.LogErrorAsync($"Error retrieving occupied rooms for date: {ex.Message}");
                throw new Exception($"Error in LoadOccupiedRoomsForDate: {ex.Message}", ex);
            }
        }

        public async Task<DataTable> LoadRecentReservations()
        {
            try { return await _dashboardRepository.LoadRecentReservations(); }
            catch(Exception ex) 
            {
                await Logs.LogErrorAsync($"Error retrieving recent reservations: {ex.Message}");
                throw new Exception($"Error in LoadRecentReservations: {ex.Message}", ex); 
            }
        }

        public async Task<DataTable> LoadReservationCalendar()
        {
            try { return await _dashboardRepository.LoadReservationCalendar(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error retrieving reservation calendar data: {ex.Message}");
                throw new Exception($"Error in LoadReservationCalendar: {ex.Message}", ex);
            }
        }
    }
}
