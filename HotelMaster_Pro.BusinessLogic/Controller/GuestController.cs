using HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class GuestController
    {
        private GuestRepository _guestRepository;
        public GuestController() { _guestRepository = new GuestRepository(); }
        public async Task DeleteGuest(int selectedGuestId)
        {
            if (selectedGuestId <= 0)
            {
                throw new DeleteGuestException("Invalid Guest ID provided.");
            }
            await _guestRepository.DeleteGuest(selectedGuestId);
        }
        public async Task<DataTable> LoadGuests()
        {
            try
            {
                return await _guestRepository.GetAllGuest();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<string> ValidateGuest(GuestModel guest)
        {
            if (string.IsNullOrWhiteSpace(guest.FirstName))
                throw new FirstnameException("First name is required.");

            if (string.IsNullOrWhiteSpace(guest.LastName))
                throw new LastnameException("Last name is required.");

            if (guest.DateOfBirth.Value > DateTime.Today)
                throw new DateOfBirthException("Date of birth cannot be in the future.");

            if (guest.DateOfBirth.Value > DateTime.Today.AddYears(-18))
                throw new DateOfBirthException("Guest must be at least 18 years old.");

            if (string.IsNullOrWhiteSpace(guest.Sex))
                throw new GenderException("Sex must not be empty!");

            if (string.IsNullOrWhiteSpace(guest.Address))
                throw new AddressException("Address is required.");

            if (string.IsNullOrWhiteSpace(guest.Email) || !IsValidEmail(guest.Email))
                throw new EmailAddressException("Please enter a valid email address.");

            if (!Regex.IsMatch(guest.Phone, @"^\d+$"))
                throw new PhoneNumberException("Phone number must contain only digits.");

            if (string.IsNullOrWhiteSpace(guest.Phone))
                throw new PhoneNumberException("Phone number is required!");

            if (string.IsNullOrWhiteSpace(guest.PhoneCode))
                throw new PhoneNumberException("Phone country/region is required!");
            return await _guestRepository.SaveGuest(guest);
        }
        public async Task<DataTable> ValidateSearch(string v)
        {
            return await _guestRepository.SearchGuest(v);
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch { return false; }
        }
        public async Task<List<string>> GetDistinctGuestValues(string columnName)
        {
            var allowedColumns = new List<string> { "Sex", "PhoneCode", "YearOfBirth" };
            if (!allowedColumns.Contains(columnName)) throw new ArgumentException("Invalid column name for filtering."); 
            return await _guestRepository.GetDistinctValues(columnName);
        }
        public async Task<DataTable> LoadGuestsByFilter(string columnName, string filterValue)
        {
            var allowedColumns = new List<string> { "Sex", "PhoneCode", "YearOfBirth" };
            if (!allowedColumns.Contains(columnName)) throw new ArgumentException("Invalid column name for filtering."); 
            return await _guestRepository.GetGuestsFiltered(columnName, filterValue);
        }
        public async Task<DataTable> GetFilteredGuest(string searchTerm, string filterColumn, string filterValue)
        {
            var query = new StringBuilder("SELECT * FROM Guests");
            var conditions = new List<string>();
            var parameters = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                conditions.Add("(FirstName LIKE @Search OR LastName LIKE @Search OR Email LIKE @Search OR Phone LIKE @Search)");
                parameters.Add(new SqlParameter("@Search", $"%{searchTerm}%"));
            }
            if (!string.IsNullOrWhiteSpace(filterColumn) && !string.IsNullOrWhiteSpace(filterValue))
            {
                string safeColumnName = "";
                switch (filterColumn)
                {
                    case "Sex":
                        safeColumnName = "Sex";
                        parameters.Add(new SqlParameter("@FilterValue", filterValue));
                        break;
                    case "PhoneCode":
                        safeColumnName = "PhoneCode";
                        parameters.Add(new SqlParameter("@FilterValue", filterValue));
                        break;
                    case "YearOfBirth":
                        conditions.Add("YEAR(DateOfBirth) = @FilterValue");
                        parameters.Add(new SqlParameter("@FilterValue", Convert.ToInt32(filterValue)));
                        break;
                }
                if (!string.IsNullOrEmpty(safeColumnName)) conditions.Add($"{safeColumnName} = @FilterValue"); 
            }
            if (conditions.Count > 0)
            {
                query.Append(" WHERE ");
                query.Append(string.Join(" AND ", conditions));
            }
            return await _guestRepository.GetGuestsByCustomFilter(query.ToString(), parameters);
        }
    }
}
