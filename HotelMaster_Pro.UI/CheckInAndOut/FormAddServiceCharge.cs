using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.CheckInAndOut
{
    public partial class FormAddServiceCharge : KryptonForm
    {
        private int reservationId = 0;
        private string guestName = "";
        public FormAddServiceCharge(int reservationId, string guestName)
        {
            this.reservationId = reservationId;
            this.guestName = guestName;
            InitializeComponent();
            dtpServiceDate.MinDate = DateTime.Now;
        }

        private async void FormAddServiceCharge_Load(object sender, EventArgs e)
        {
            lblServiceFor.Text = $"{guestName}";
            await LoadServices();
            dtpServiceDate.Value = DateTime.Now;
        }

        private async Task LoadServices()
        {
            AddServiceChargeController controller = new AddServiceChargeController();
            try
            {
                DataTable services = await controller.GetServices();
                cbService.DataSource = services;
                cbService.DisplayMember = "ServiceName";
                cbService.ValueMember = "ServiceID";
                cbService.SelectedIndex = -1;
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred while loading services: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error loading services in FormAddServiceCharge: {ex.Message}");
            }
        }

        private void btnSelectService_Click(object sender, EventArgs e)
        {
            FormSelectServices formSelectServices = new FormSelectServices();
            if (formSelectServices.ShowDialog() == DialogResult.OK) { cbService.SelectedValue = formSelectServices.selectedServiceId; }
        }

        private void cbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbService.SelectedIndex >= 0)
            {
                DataRowView selectedRow = (DataRowView)cbService.SelectedItem;
                decimal price = Convert.ToDecimal(selectedRow["Price"]);
                int quantity = (int)numQuantity.Value;
                decimal total = price * quantity;

                lblPrice.Text = $"Price: ₱{price:N2}";
                lblTotal.Text = $"Total: ₱{total:N2}";
            }
        }

        private void numQuantity_ValueChanged(object sender, EventArgs e) { cbService_SelectedIndexChanged(sender, e); }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            AddServiceChargeController controller = new AddServiceChargeController();
            if (!controller.ValidateService(reservationId, (int)cbService.SelectedValue, dtpServiceDate.Value, (int)numQuantity.Value)) return;
            try
            {
                AddServiceModel addServiceModel = new AddServiceModel()
                {
                    ReservationId = reservationId,
                    ServiceId = (int)cbService.SelectedValue,
                    ServiceDate = dtpServiceDate.Value,
                    Quantity = (int)numQuantity.Value
                };
                int result = await controller.AddService(addServiceModel);
                if (result <= 0)
                {
                    MessageBox.Show("Failed to add service. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Added service {cbService.Text} to reservation #{reservationId}");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while adding the service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error adding service in FormAddServiceCharge: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) { this.Close(); }
    }
}
