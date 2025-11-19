using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.UI.GuestManagement;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormGuestManagement : KryptonForm
    {
        private int selectedGuestId = 0;
        private GuestController guestController;
        private int TotalRecords = 0;
        public FormGuestManagement()
        {
            InitializeComponent();
        }
        private async void FormGuestManagement_Load(object sender, EventArgs e)
        {
            refreshTimer.Start();
            await LoadGuestList();
            SetupDataGridView();
            SetupFilterControls();
            //logs the activity
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Accessed Guest Management");
        }
        private void SetupFilterControls()
        {
            cbFilterColumn.Items.Clear();
            cbFilterColumn.Items.Add("Gender");
            cbFilterColumn.Items.Add("Phone");
            cbFilterColumn.Items.Add("YearOfBirth");

            cbFilterValue.Enabled = false;
            btnClear.Enabled = false;
        }
        private async Task LoadGuestList()
        {
            string searchTerm = txtSearch.Text.Trim();
            string filterColumn = cbFilterColumn.SelectedItem?.ToString();
            string filterValue = cbFilterValue.Text.Trim();

            btnClear.Enabled = !string.IsNullOrWhiteSpace(searchTerm) || !string.IsNullOrWhiteSpace(filterValue);
            try
            {
                if (guestController == null)
                    guestController = new GuestController();

                DataTable resultData = await guestController.GetFilteredGuest(searchTerm, filterColumn, filterValue);
                dgvGuestList.DataSource = resultData;

                TotalRecords = resultData.Rows.Count;

                if (TotalRecords > 0) lblRecords.Text = $"Found {TotalRecords} record(s)"; 
                else lblRecords.Text = "No records found."; 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvGuestList.DataSource = null;
                lblRecords.Text = "Error";
            }

        }
        private void SetupDataGridView()
        {
            dgvGuestList.ReadOnly = true;
            dgvGuestList.AllowUserToAddRows = false;
            dgvGuestList.MultiSelect = false;
            if (dgvGuestList.Columns.Count > 0)
            {
                dgvGuestList.Columns["GuestID"].Visible = false;
                dgvGuestList.Columns["FirstName"].HeaderText = "First Name";
                dgvGuestList.Columns["LastName"].HeaderText = "Last Name";
                dgvGuestList.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                dgvGuestList.Columns["Gender"].HeaderText = "Gender";
                dgvGuestList.Columns["Phone"].HeaderText = "Phone";
                dgvGuestList.Columns["EmergencyContact"].HeaderText = "Emergency Contact";
                dgvGuestList.Columns["Email"].HeaderText = "Email";
                dgvGuestList.Columns["Address"].HeaderText = "Address";
                dgvGuestList.Columns["DateOfBirth"].DefaultCellStyle.Format = "MM/dd/yyyy";

                Functions.AutoSizeColumnToFitEqually(dgvGuestList);
            }
        }
        private void dgvGuestList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView grid = sender as KryptonDataGridView;
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];

                selectedGuestId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["GuestID"].Value);
                cmsRightClick.Show(Cursor.Position);
            }
        }

        #region Button Events
        private async void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cbFilterColumn.SelectedIndex = -1;
            cbFilterValue.Items.Clear();
            cbFilterValue.Text = string.Empty;
            cbFilterValue.Enabled = false;
            await LoadGuestList();
        }
        private async void btnNew_Click(object sender, EventArgs e)
        {
            FormAddGuest formAddGuest = new FormAddGuest();
            formAddGuest.ShowDialog();
            await LoadGuestList();
        }
        #endregion

        #region Text Changed Events
        private async void txtSearch_TextChanged(object sender, EventArgs e) { await LoadGuestList(); }

        #endregion

        #region Context Menu Events
        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddGuest frmAddGuest = new FormAddGuest();
            if (selectedGuestId == 0)
            {
                MessageBox.Show("Please select a guest to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmAddGuest.selectedGuestId = selectedGuestId;

            frmAddGuest.GuestDataRow = dgvGuestList.CurrentRow;
            frmAddGuest.ShowDialog();
            await LoadGuestList();
            
        }
        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedGuestId == 0)
            {
                MessageBox.Show("Please select a guest to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string guestName = $"{dgvGuestList.CurrentRow.Cells["FirstName"].Value} {dgvGuestList.CurrentRow.Cells["LastName"].Value}";
            if (MessageBox.Show($"Are you sure you want to delete guest '{guestName}'?\n\n" +
                "This action cannot be undone.", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            try
            {
                await guestController.DeleteGuest(selectedGuestId);

                MessageBox.Show("Guest deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadGuestList();
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username,
                    $"Deleted guest '{guestName}' (ID: {selectedGuestId})");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting guest: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"User: {SessionManager.CurrentUser.username} Failed to delete guest '{guestName}' (ID: {selectedGuestId}): {ex.Message}");
            }
        }
        private async void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var sb = Functions.CopyToClipboard(dgvGuestList);
                if (sb.Length > 0)
                {
                    Clipboard.SetText(sb.ToString());
                    MessageBox.Show("Row data has been copied to the clipboard.", "Copy Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Please select a row to copy.", "No Row Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Copied guest '{dgvGuestList.CurrentRow.Cells["FirstName"].Value} {dgvGuestList.CurrentRow.Cells["LastName"].Value}' details to clipboard");
            }
        }
        #endregion

        #region SelectedIndexChanged
        private async void cbFilterColumn_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbFilterValue.Items.Clear();
            cbFilterValue.Text = string.Empty;

            cbFilterValue.DropDownStyle = ComboBoxStyle.DropDown;
            cbFilterValue.AutoCompleteMode = AutoCompleteMode.None;
            cbFilterValue.AutoCompleteSource = AutoCompleteSource.None;

            string selectedColumn = cbFilterColumn.SelectedItem?.ToString();

            if (cbFilterColumn.SelectedItem == null)
            {
                cbFilterValue.Items.Clear();
                cbFilterValue.Text = string.Empty;
                cbFilterValue.Enabled = false;
                await LoadGuestList();
                return;
            }

            try
            {
                var distinctValues = await guestController.GetDistinctGuestValues(selectedColumn);
                cbFilterValue.Items.Clear();
                cbFilterValue.Items.AddRange(distinctValues.ToArray());
                cbFilterValue.Enabled = true;

                if (selectedColumn == "Gender") { cbFilterValue.DropDownStyle = ComboBoxStyle.DropDownList; }
                else
                {
                    cbFilterValue.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cbFilterValue.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error loading filter values: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private async void cbFilterValue_SelectedIndexChanged(object sender, EventArgs e)  { await LoadGuestList(); }


        #endregion

        private void cbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            string selectedColumn = cbFilterColumn.Text;

            if (selectedColumn == "Phone" || selectedColumn == "YearOfBirth")
            {
                // Numbers Only
                if (!char.IsDigit(e.KeyChar)) e.Handled = true;
            }
            else if (selectedColumn == "Gender")
            {
                // Letters Only
                if (!char.IsLetter(e.KeyChar)) e.Handled = true;
            }   
            else
            {
                // Allow letters, symbols, punctuation, etc., but block digits.
                if (char.IsDigit(e.KeyChar)) e.Handled = true;
            }
        }

        private async void refreshTimer_Tick(object sender, EventArgs e)
        {
            refreshTimer.Stop();
            await LoadGuestList();
            refreshTimer.Start();
        }
    }
}
