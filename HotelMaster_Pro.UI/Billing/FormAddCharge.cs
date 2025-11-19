using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;

namespace HotelMaster_Pro.UI.Billing
{
    public partial class FormAddCharge : KryptonForm
    {
        private int reservationId = 0;
        public FormAddCharge()
        {
            InitializeComponent();
        }
        public FormAddCharge(int reservationId): this() { this.reservationId = reservationId; }

        private void FormAddCharge_Load(object sender, EventArgs e)
        {
            dtpServiceDate.MinDate = DateTime.Now;
            dtpServiceDate.Value = DateTime.Now;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            AddChargeController addChargeController = new AddChargeController();
            try
            {
                if (!addChargeController.ValidateFields(txtDescription.Text, numAmount)) return;

                ChargeModel cm = new ChargeModel()
                {
                    ReservationID = reservationId,
                    ServiceDate = dtpServiceDate.Value,
                    Description = new StringBuilder(txtDescription.Text.Trim()),
                    Amount = numAmount.Value
                };

                bool isAdded = await addChargeController.AddCharge(cm);
                if (isAdded)
                {
                    MessageBox.Show("Charge added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await Logs.LogInformationAsync($"Charge added: ReservationID={cm.ReservationID}, Amount={cm.Amount}, Description={cm.Description}");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add charge. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    await Logs.LogWarningAsync($"Failed to add charge for ReservationID={cm.ReservationID}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred.\n\nError Details: {ex.Message}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error during validation in Add Charge: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
