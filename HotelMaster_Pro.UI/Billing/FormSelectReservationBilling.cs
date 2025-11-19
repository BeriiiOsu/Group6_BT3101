using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Billing
{
    public partial class FormSelectReservationBilling : KryptonForm
    {
        public int ReservationId { get; set; } = 0;
        public FormSelectReservationBilling()
        {
            InitializeComponent();
        }

        private async void FormSelectReservationBilling_Load(object sender, EventArgs e)
        {
            await LoadReservationBillings();
        }

        private async Task LoadReservationBillings()
        {
            BillingController billingController = new BillingController();
            lblAvailableReservationCount.Text = "Loading...";
            try
            {
                DataTable dataTable = await billingController.GetAllAvailableReservation();

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    dgvReservations.DataSource = dataTable;
                    SetupReservationDataGridView();
                    lblNoReservation.Visible = false;
                    await Logs.LogInformationAsync($"Loaded {dataTable.Rows.Count} available reservations for billing");
                }
                else
                {
                    dgvReservations.DataSource = null;
                    lblNoReservation.Visible = true;
                    //MessageBox.Show("No available reservations found for billing.",
                    //    "No Reservations Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await Logs.LogWarningAsync("No available reservations found for billing");
                }

                lblAvailableReservationCount.Text = $"{dataTable.Rows.Count.ToString()} reservation(s) available";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading available reservations: {ex.Message}");
                MessageBox.Show($"An error occurred while loading reservations: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupReservationDataGridView()
        {
            dgvReservations.ReadOnly = true;
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.MultiSelect = false;
            if (dgvReservations.Columns.Count > 0)
            {
                dgvReservations.Columns["ReservationID"].Visible = false;
                dgvReservations.Columns["DisplayText"].HeaderText = "Reservation Details";
                dgvReservations.Columns["Phone"].HeaderText = "Phone";
                dgvReservations.Columns["Email"].HeaderText = "Email";
                dgvReservations.Columns["DateOfBirth"].HeaderText = "Birthdate";
                dgvReservations.Columns["CreatedDate"].HeaderText = "Created Date";
                dgvReservations.Columns["DateOfBirth"].DefaultCellStyle.Format = "MMMM dd, yyyy";
                dgvReservations.Columns["Status"].HeaderText = "Status";
                Functions.AutoSizeColumnToFit(dgvReservations);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(dgvReservations.SelectedRows.Count > 0)
            {
                ReservationId = Convert.ToInt32(dgvReservations.SelectedRows[0].Cells["ReservationID"].Value);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else MessageBox.Show("Please select a reservation to proceed.", "No Reservation Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
        }

        private void btnCancel_Click(object sender, EventArgs e) { this.Close(); }

        private void dgvReservations_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if(e.RowIndex >= 0) btnSave_Click(sender, e); }
    }
}
