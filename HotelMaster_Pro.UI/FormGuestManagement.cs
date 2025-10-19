using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using HotelMaster_Pro.Model.Constants;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormGuestManagement : KryptonForm
    {
        private bool isEditMode = false;
        private int selectedGuestId = 0;
        private GuestController guestController;
        private int TotalRecords = 0;
        private DateTime legalAge = DateTime.Parse($"01/01/{DateTime.Now.Year - 18}");
        private GuestModel guest;
        public FormGuestManagement()
        {
            InitializeComponent();
        }
        private async void FormGuestManagement_Load(object sender, EventArgs e)
        {
            await LoadGuestList();
            SetupDataGridView();
            ClearForms();
            LoadGuestManagement();
            SetupFilterControls();
            SetFormMode(false);
            //logs the activity
            if (dgvGuestList.Rows.Count > 0)
                dgvGuestList_SelectionChanged(null, null);
        }
        private void SetupFilterControls()
        {
            cbFilterColumn.Items.Clear();
            cbFilterColumn.Items.Add("Sex");
            cbFilterColumn.Items.Add("PhoneCode");
            cbFilterColumn.Items.Add("YearOfBirth");

            cbFilterValue.Enabled = false;
            btnClear.Enabled = false;
        }
        private async Task LoadGuestList()
        {
            this.dgvGuestList.SelectionChanged -= new System.EventHandler(this.dgvGuestList_SelectionChanged);

            guestController = new GuestController();
            DataTable guestData = await guestController.LoadGuests();
            TotalRecords = guestData.Rows.Count;
            dgvGuestList.DataSource = guestData;
            lblRecords.Text = $"Total Records: {TotalRecords}";

            this.dgvGuestList.SelectionChanged += new System.EventHandler(this.dgvGuestList_SelectionChanged);
        }
        private void LoadGuestManagement()
        {
            cbSex.Items.AddRange(new string[] { "Male", "Female" });
            foreach (CountryInfoModel country in CountryData.AllCountries)
                cbPhone.Items.Add($"{country.Name} {country.PhoneCode}");

            cbPhone.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            dpDateBirth.MaxDate = legalAge;
        }
        private void SetupDataGridView()
        {
            dgvGuestList.ReadOnly = true;
            dgvGuestList.AllowUserToAddRows = false;
            if (dgvGuestList.Columns.Count > 0)
            {
                dgvGuestList.Columns["GuestID"].Visible = false;
                dgvGuestList.Columns["FirstName"].HeaderText = "First Name";
                dgvGuestList.Columns["LastName"].HeaderText = "Last Name";
                dgvGuestList.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                dgvGuestList.Columns["Sex"].HeaderText = "Sex";
                dgvGuestList.Columns["Phone"].HeaderText = "Phone";
                dgvGuestList.Columns["PhoneCode"].HeaderText = "Phone Code";
                dgvGuestList.Columns["Email"].HeaderText = "Email";
                dgvGuestList.Columns["Address"].HeaderText = "Address";
                dgvGuestList.Columns["DateOfBirth"].DefaultCellStyle.Format = "MM/dd/yyyy";
            }
        }
        private void ClearForms()
        {
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            cbSex.SelectedIndex = -1;
            dpDateBirth.Value = legalAge;
            cbPhone.SelectedIndex = -1;
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtSearch.Clear();
            selectedGuestId = 0;
        }
        private void SetFormMode(bool editMode)
        {
            isEditMode = editMode;
            btnNew.Enabled = !editMode;
            btnSave.Enabled = editMode;
            btnCancel.Enabled = editMode;

            txtFirstName.Enabled = editMode;
            txtMiddleName.Enabled = editMode;
            txtLastName.Enabled = editMode;
            dpDateBirth.Enabled = editMode;
            cbSex.Enabled = editMode;
            cbPhone.Enabled = editMode;
            txtPhone.Enabled = editMode;
            txtEmail.Enabled = editMode;
            txtAddress.Enabled = editMode;
        }
        private void dgvGuestList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGuestList.CurrentRow != null && !isEditMode)
            {
                DisplayGuestDetails(dgvGuestList.CurrentRow);
            }
        }
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
        private void dgvGuestList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView grid = sender as KryptonDataGridView;
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;

                DisplayGuestDetails(grid.Rows[e.RowIndex]);
                cmsRightClick.Show(Cursor.Position);
            }
        }
        private void DisplayGuestDetails(DataGridViewRow row)
        {
            if (row == null) return;

            selectedGuestId = Convert.ToInt32(row.Cells["GuestID"].Value);
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
            txtMiddleName.Text = row.Cells["MiddleName"].Value?.ToString() ?? "";
            txtLastName.Text = row.Cells["LastName"].Value?.ToString() ?? "";

            if (row.Cells["DateOfBirth"].Value != DBNull.Value)
                dpDateBirth.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            else
                dpDateBirth.Value = DateTime.Today.AddYears(-25);

            string sexValue = row.Cells["Sex"].Value?.ToString() ?? "";
            cbSex.Text = sexValue.Trim();

            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            string phonecode = row.Cells["PhoneCode"].Value?.ToString() ?? "";

            for (int i = 0; i < cbPhone.Items.Count; i++)
            {
                if (cbPhone.Items[i].ToString().Contains(phonecode))
                {
                    cbPhone.SelectedIndex = i;
                    break;
                }
            }

            if (cbPhone.SelectedIndex == -1 && !string.IsNullOrEmpty(phonecode))
            {
                cbPhone.Items.Add(phonecode);
                cbPhone.SelectedIndex = cbPhone.Items.Count - 1;
            }
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
        }

        #region Button Events
        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForms();
            SetFormMode(true);
            txtFirstName.Focus();
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            guestController = new GuestController();
            try
            {
                guest = new GuestModel();
                string result = await guestController.ValidateGuest(guest = new GuestModel
                {
                    GuestId = selectedGuestId,
                    FirstName = txtFirstName.Text,
                    MiddleName = txtMiddleName.Text,
                    LastName = txtLastName.Text,
                    DateOfBirth = dpDateBirth.Value,
                    Sex = cbSex.Text,
                    Address = txtAddress.Text,
                    Email = txtEmail.Text,
                    PhoneCode = cbPhone.Text,
                    Phone = txtPhone.Text
                });
                if (result == "Added")
                {
                    //success
                    MessageBox.Show("Guest saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadGuestList();
                    ClearForms();
                    SetFormMode(false);
                }
                else if (result == "Updated")
                {
                    //updated
                    MessageBox.Show("Guest updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadGuestList();
                    ClearForms();
                    SetFormMode(false);
                }
                else
                {
                    MessageBox.Show(result, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FirstnameException ex)
            {
                await Logs.LogErrorAsync($"Firstname validation error: {ex.Message}");
                lblFirstname.Visible = true;
                lblFirstname.Text = ex.Message;
                txtFirstName.Focus();
                Functions.Shake(this);
            }
            catch (LastnameException ex)
            {
                await Logs.LogErrorAsync($"Lastname validation error: {ex.Message}");
                lblLastname.Visible = true;
                lblLastname.Text = ex.Message;
                txtLastName.Focus();
                Functions.Shake(this);
            }
            catch (AddressException ex)
            {
                await Logs.LogErrorAsync($"Address validation error: {ex.Message}");
                lblAddress.Visible = true;
                lblAddress.Text = ex.Message;
                txtAddress.Focus();
                Functions.Shake(this);
            }
            catch (DateOfBirthException ex)
            {
                await Logs.LogErrorAsync($"Date of Birth validation error: {ex.Message}");
                lblDOB.Visible = true;
                lblDOB.Text = ex.Message;
                dpDateBirth.Focus();
                Functions.Shake(this);
            }
            catch (EmailAddressException ex)
            {
                await Logs.LogErrorAsync($"Email validation error: {ex.Message}");
                lblEmail.Visible = true;
                lblEmail.Text = ex.Message;
                txtEmail.Focus();
                Functions.Shake(this);
            }
            catch (GenderException ex)
            {
                await Logs.LogErrorAsync($"Gender validation error: {ex.Message}");
                lblSex.Visible = true;
                lblSex.Text = ex.Message;
                cbSex.Focus();
                Functions.Shake(this);
            }
            catch (PhoneNumberException ex)
            {
                if (ex.Message.Equals("Phone number must contain only digits.") || ex.Message.Equals("Phone number is required!"))
                {
                    await Logs.LogErrorAsync($"Phone validation error: {ex.Message}");
                    lblPhone.Visible = true;
                    lblPhone.Text = ex.Message;
                    txtPhone.Focus();
                }
                else
                {
                    await Logs.LogErrorAsync($"Phone code validation error: {ex.Message}");
                    lblPhone.Visible = true;
                    lblPhone.Text = ex.Message;
                    cbPhone.Focus();
                }
                Functions.Shake(this);
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Unexpected error saving guest: {ex.Message}");
                Functions.Shake(this);
                MessageBox.Show(ex.Message);
            }

        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForms();
            SetFormMode(false);
            if (dgvGuestList.Rows.Count > 0 && dgvGuestList.CurrentRow != null)
            {
                dgvGuestList_SelectionChanged(sender, e);
            }
        }
        private async void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cbFilterColumn.SelectedIndex = -1;
            cbFilterValue.Items.Clear();
            cbFilterValue.Text = string.Empty;
            cbFilterValue.Enabled = false;
            await LoadGuestList();
        }
        #endregion

        #region Text Changed Events
        private void txtFirstName_TextChanged(object sender, EventArgs e) { lblFirstname.Visible = false; }
        private void txtLastName_TextChanged(object sender, EventArgs e) { lblLastname.Visible = false; }
        private void dpDateBirth_ValueChanged(object sender, EventArgs e) { lblDOB.Visible = false; }
        private void txtAddress_TextChanged(object sender, EventArgs e) { lblAddress.Visible = false; }
        private void txtEmail_TextChanged(object sender, EventArgs e) { lblEmail.Visible = false; }
        private void cbSex_SelectedIndexChanged(object sender, EventArgs e) { lblSex.Visible = false; }
        private void cbPhone_SelectedIndexChanged(object sender, EventArgs e) { lblPhone.Visible = false; }
        private void txtPhone_TextChanged(object sender, EventArgs e) { lblPhone.Visible = false; }
        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                await LoadGuestList();
                lblRecords.Text = $"Total Records: {dgvGuestList.Rows.Count}";
            }
            guestController = new GuestController();
            try
            {
                DataTable searchResult = await guestController.ValidateSearch(txtSearch.Text.Trim());
                dgvGuestList.DataSource = searchResult;
                lblRecords.Text = $"Found {searchResult.Rows.Count} record(s)";
                return;
            }
            catch (SearchException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        #endregion

        #region Context Menu Events
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedGuestId == 0)
            {
                MessageBox.Show("Please select a guest to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetFormMode(true);
            txtFirstName.Focus();
        }
        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedGuestId == 0)
            {
                MessageBox.Show("Please select a guest to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string guestName = $"{txtFirstName.Text} {txtLastName.Text}";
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
                ClearForms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting guest: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Copied guest '{txtFirstName.Text} {txtLastName.Text}' details to clipboard");
            }
        }
        #endregion

        #region SelectedIndexChanged
        private async void cbFilterColumn_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterColumn.SelectedItem == null)
            {
                cbFilterValue.Items.Clear();
                cbFilterValue.Text = string.Empty;
                cbFilterValue.Enabled = false;
                return;
            }
            try
            {
                string selectedColumn = cbFilterColumn.SelectedItem.ToString();
                var distinctValues = await guestController.GetDistinctGuestValues(selectedColumn);
                cbFilterValue.Items.Clear();
                cbFilterValue.Items.AddRange(distinctValues.ToArray());
                cbFilterValue.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading filter values: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void cbFilterValue_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterColumn.SelectedItem == null || cbFilterValue.SelectedItem == null)
                return;

            try
            {
                string column = cbFilterColumn.SelectedItem.ToString();
                string value = cbFilterValue.SelectedItem.ToString();
                DataTable filteredData = await guestController.LoadGuestsByFilter(column, value);
                dgvGuestList.DataSource = filteredData;
                lblRecords.Text = $"Filtered Records: {filteredData.Rows.Count}";
                btnClear.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying filter: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
