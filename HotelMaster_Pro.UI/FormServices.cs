using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormServices : KryptonForm
    {
        private DataTable serviceTable;
        private int selectedServiceId = 0;
        private bool isEditMode = false;
        private int TotalServices = 0;
        private ServiceController serviceController;
        public FormServices()
        {
            InitializeComponent();
        }

        private async void FormServices_Load(object sender, EventArgs e)
        {
            this.dgvServices.SelectionChanged -= new System.EventHandler(this.dgvServices_SelectionChanged);
            await LoadServices();
            SetupDataGridView();
            ClearForm();
            SetFormMode(false);
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Opened Service Management");
            this.dgvServices.SelectionChanged += new System.EventHandler(this.dgvServices_SelectionChanged);
        }


        private async Task LoadServices()
        {
            serviceController = new ServiceController();
            serviceTable = await serviceController.LoadServices();
            TotalServices = serviceTable.Rows.Count;
            dgvServices.DataSource = serviceTable;
            lblTotalServicesCount.Text = $"Total Services: {TotalServices}";
        }

        private void SetupDataGridView()
        {
            dgvServices.ReadOnly = true;
            dgvServices.AllowUserToAddRows = false;
            if (dgvServices.Columns.Count > 0)
            {
                dgvServices.Columns["ServiceID"].Visible = false;
                dgvServices.Columns["ServiceName"].HeaderText = "Service Name";
                dgvServices.Columns["Description"].HeaderText = "Description";
                dgvServices.Columns["Price"].HeaderText = "Price";

                dgvServices.Columns["Price"].DefaultCellStyle.Format = "C2";
                dgvServices.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void ClearForm()
        {
            txtServiceName.Clear();
            txtDescription.Clear();
            numPrice.Value = 0;
            selectedServiceId = 0;
            isEditMode = false;
        }

        private void SetFormMode(bool editMode)
        {
            isEditMode = editMode;
            btnNew.Enabled = !editMode;
            //btnEdit.Enabled = !editMode && selectedServiceId > 0;
            //btnDelete.Enabled = !editMode && selectedServiceId > 0;
            btnSave.Enabled = editMode;
            btnCancel.Enabled = editMode;

            txtServiceName.Enabled = editMode;
            txtDescription.Enabled = editMode;
            numPrice.Enabled = editMode;

            dgvServices.Enabled = !editMode;
        }

        #region Buttons
        private void btnNew_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }
        #endregion

        private void dgvServices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow != null && isEditMode)
                DisplayServicesDetails(dgvServices.CurrentRow);
        }

        private void DisplayServicesDetails(DataGridViewRow currentRow)
        {
            if(currentRow == null) return;

            DataGridViewRow row = dgvServices.CurrentRow;
            selectedServiceId = Convert.ToInt32(row.Cells["ServiceID"].Value);
            txtServiceName.Text = row.Cells["ServiceName"].Value?.ToString() ?? "";
            txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            numPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedServiceId == 0)
            {
                MessageBox.Show("Please select a service to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetFormMode(true);
            txtServiceName.Focus();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedServiceId == 0)
            {
                MessageBox.Show("Please select a service to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
    }
}
