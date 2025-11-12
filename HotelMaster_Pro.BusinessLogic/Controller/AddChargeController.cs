using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class AddChargeController
    {
        private readonly AddChargeRepository _addChargeRepository;
        public AddChargeController() { _addChargeRepository = new AddChargeRepository(); }
        public async Task<bool> AddCharge(ChargeModel cm)
        {
            try { return await _addChargeRepository.AddCharge(cm); }
            catch(Exception ex) { throw new Exception($"Failed to add charge: {ex.Message}"); }
        }

        public bool ValidateFields(string description, KryptonNumericUpDown numAmount)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.");
            if (numAmount.Value <= 0)
                throw new InvalidOperationException("Amount must be greater than zero.");
            return true;
        }
    }
}
