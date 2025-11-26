using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.UI.Services;
using Krypton.Toolkit;
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormServices : KryptonForm
    {
        private int selectedServiceId = 0;
        private int TotalServices = 0;
        public FormServices()
        {
            InitializeComponent();
        }

        private async void FormServices_Load(object sender, EventArgs e)
        {
            await LoadServices();
            SetupDataGridView();
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Opened Service Management");
        }


        private async Task LoadServices()
        {
            string searchTerm = txtSearch.Text.Trim();
            try
            {
                ServiceController serviceController = new ServiceController();

                var resultData = await serviceController.GetSearchServices(searchTerm);
                dgvServices.DataSource = resultData;

                TotalServices = resultData.Rows.Count;
                if (TotalServices > 0) lblTotalServicesCount.Text = $"Total Services: {TotalServices}";
                else lblTotalServicesCount.Text = "No services found.";

                Functions.ServiceGridColorSetter(dgvServices);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvServices.DataSource = null;
                lblTotalServicesCount.Text = "Error";
            }
        }

        private void SetupDataGridView()
        {
            dgvServices.ReadOnly = true;
            dgvServices.MultiSelect = false;
            dgvServices.AllowUserToAddRows = false;
            if (dgvServices.Columns.Count > 0)
            {
                dgvServices.Columns["ServiceID"].Visible = false;

                dgvServices.Columns["ServiceName"].HeaderText = "Service Name";
                dgvServices.Columns["ServiceName"].DisplayIndex = 0;
                dgvServices.Columns["ServiceName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

                dgvServices.Columns["Price"].HeaderText = "Price";
                dgvServices.Columns["Price"].DefaultCellStyle.Format = "C2";
                dgvServices.Columns["Price"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");
                dgvServices.Columns["Price"].DisplayIndex = 1;
                //dgvServices.Columns["Price"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

                dgvServices.Columns["Description"].HeaderText = "Description";
                dgvServices.Columns["Description"].DisplayIndex = 2;
                //dgvServices.Columns["Description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvServices.Columns["ServiceStatus"].HeaderText = "Status";
                dgvServices.Columns["ServiceStatus"].DisplayIndex = 4;
                dgvServices.Columns["ServiceStatus"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

                Functions.AutoSizeColumnToFitEqually(dgvServices);
                Functions.ServiceGridColorSetter(dgvServices);
            }
        }

        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddService formAddService = new FormAddService();
            if (selectedServiceId == 0)
            {
                MessageBox.Show("Please select a service to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            formAddService.selectedServiceId = selectedServiceId;
            formAddService.ServiceDataRow = dgvServices.CurrentRow;
            formAddService.ShowDialog();
            await LoadServices();
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedServiceId == 0)
            {
                MessageBox.Show("Please select a service to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string serviceName = dgvServices.CurrentRow.Cells["ServiceName"].Value.ToString();
            if (MessageBox.Show($"Are you sure you want to delete the service '{serviceName}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            try
            {
                ServiceController serviceController = new ServiceController();
                await serviceController.DeleteService(selectedServiceId);

                MessageBox.Show("Service deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadServices();
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Deleted service '{serviceName}' (ID: {selectedServiceId})");
            }catch(Exception ex)
            {
                MessageBox.Show($"Error deleting service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnNewService_Click(object sender, EventArgs e)
        {
            FormAddService formAddService = new FormAddService();
            formAddService.ShowDialog();
            await LoadServices();
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e) { await LoadServices(); }

        private async void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var sb = Functions.CopyToClipboard(dgvServices);
                if(sb.Length > 0)
                {
                    Clipboard.SetText(sb.ToString());
                    MessageBox.Show("Row data has been copied to the clipboard.", "Copy Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }catch(Exception ex)
            {
                MessageBox.Show($"Error copying data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Copied service '{dgvServices.CurrentRow.Cells["ServiceName"].Value}' details to clipboard");
            }
        }

        private void dgvServices_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView dgv = sender as KryptonDataGridView;
            if(e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv.ClearSelection();
                dgv.Rows[e.RowIndex].Selected = true;
                selectedServiceId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ServiceID"].Value);
                cmsRightClick.Show(Cursor.Position);
            }
        }

        private void dgvServices_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.ServiceGridColorSetter(dgvServices); }
    }
}
