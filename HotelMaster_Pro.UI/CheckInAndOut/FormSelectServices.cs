using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.CheckInAndOut
{
    public partial class FormSelectServices : KryptonForm
    {
        public int selectedServiceId { get; set; } = 0;
        public FormSelectServices()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(dgvServiceList.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvServiceList.SelectedRows[0];
                selectedServiceId = Convert.ToInt32(row.Cells["ServiceID"].Value);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private async void FormSelectServices_Load(object sender, EventArgs e) 
        { 
            await LoadServices();
            SetUpServiceDataGridView();
        }

        private void SetUpServiceDataGridView()
        {
            dgvServiceList.ReadOnly = true;
            dgvServiceList.AllowUserToAddRows = false;
            dgvServiceList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServiceList.MultiSelect = false;
            dgvServiceList.Columns["ServiceID"].Visible = false;
            dgvServiceList.Columns["ServiceName"].HeaderText = "Service Name";
            dgvServiceList.Columns["Description"].HeaderText = "Description";
            dgvServiceList.Columns["Price"].HeaderText = "Price";
            dgvServiceList.Columns["Price"].DefaultCellStyle.Format = "C2";
            dgvServiceList.Columns["Price"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("fil-PH");
            dgvServiceList.Columns["ServiceStatus"].Visible = false;

            Functions.AutoSizeColumnToFitEqually(dgvServiceList);
        }

        private async Task LoadServices()
        {
            AddServiceChargeController controller = new AddServiceChargeController();
            try
            {
                DataTable services = await controller.GetServices();
                dgvServiceList.DataSource = services;
            }
            catch (System.Data.DataException ex)
            {
                MessageBox.Show($"A data error occurred while loading services: {ex.Message}", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Data error loading services in FormSelectServices: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"An operation error occurred while loading services: {ex.Message}", "Operation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Operation error loading services in FormSelectServices: {ex.Message}");
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Unexpected error loading services in FormSelectServices: {ex.Message}");
                throw;
            }
        }

        private void dgvServiceList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e) 
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                dgvServiceList.ClearSelection();
                dgvServiceList.Rows[e.RowIndex].Selected = true;
                btnSave_Click(sender, e);
            }
        }
    }
}
