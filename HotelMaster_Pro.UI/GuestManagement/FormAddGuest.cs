using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.GuestManagement
{
    public partial class FormAddGuest : KryptonForm
    {
        private GuestController guestController;
        private DateTime legalAge = DateTime.Now.AddYears(-18);
        private GuestModel guest;
        public DataGridViewRow GuestDataRow { get; set; }
        public int selectedGuestId { get; set; }
        public FormAddGuest()
        {
            InitializeComponent();
        }

        private void FormAddGuest_Load(object sender, EventArgs e)
        {
            LoadGuestManagement();
            if (selectedGuestId > 0 && GuestDataRow != null)
            {
                lblHeaderGuest.Text = "Edit Guest";
                DisplayGuestDetails(this.GuestDataRow);
            }
            else
            {
                lblHeaderGuest.Text = "Add Guest";
                ClearForms();
            }
        }
        private void LoadGuestManagement()
        {
            cbGender.Items.AddRange(new string[] { "Male", "Female" });
            dpDateBirth.MaxDate = legalAge;
        }

        private void ClearForms()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            cbGender.SelectedIndex = -1;
            dpDateBirth.Value = legalAge;
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtEmergency.Clear();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; }

        public void DisplayGuestDetails(DataGridViewRow row)
        {
            if (row == null) return;
            if(selectedGuestId == 0) throw new Exception();
            try
            {
                selectedGuestId = Convert.ToInt32(row.Cells["GuestID"].Value);
                txtFirstName.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
                txtLastName.Text = row.Cells["LastName"].Value?.ToString() ?? "";

                if (row.Cells["DateOfBirth"].Value != DBNull.Value)
                    dpDateBirth.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
                else
                    dpDateBirth.Value = DateTime.Today.AddYears(-25);

                string genderValue = (row.Cells["Gender"].Value?.ToString() ?? "").Trim();

                if (genderValue == "M") cbGender.SelectedItem = "Male";
                else if (genderValue == "F") cbGender.SelectedItem = "Female"; 
                else cbGender.SelectedIndex = -1;

                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtEmergency.Text = row.Cells["EmergencyContact"].Value?.ToString() ?? "";

                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"An Error Occured: {ex.Message}");
                return;
            }
        }

        #region Text Changed Events
        private void txtFirstName_TextChanged(object sender, EventArgs e) { lblFirstname.Visible = false; }
        private void txtLastName_TextChanged(object sender, EventArgs e) { lblLastname.Visible = false; }
        private void dpDateBirth_ValueChanged(object sender, EventArgs e) { lblDOB.Visible = false; }
        private void txtAddress_TextChanged(object sender, EventArgs e) { lblAddress.Visible = false; }
        private void txtEmail_TextChanged(object sender, EventArgs e) { lblEmail.Visible = false; }
        private void cbSex_SelectedIndexChanged(object sender, EventArgs e) { lblSex.Visible = false; }
        private void txtPhone_TextChanged(object sender, EventArgs e) { lblPhone.Visible = false; }
        private void txtEmergency_TextChanged(object sender, EventArgs e) { lblEmergency.Visible = false; }
        #endregion

        #region Buttons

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
                    LastName = txtLastName.Text,
                    DateOfBirth = dpDateBirth.Value,
                    Gender = cbGender.Text,
                    Address = txtAddress.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    EmergencyContact = txtEmergency.Text
                });
                if (result == "Added")
                {
                    //success
                    MessageBox.Show("Guest saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Added guest '{guest.FirstName} {guest.LastName}' (ID: {selectedGuestId})");
                    this.Close();
                }
                else if (result == "Updated")
                {
                    //updated
                    MessageBox.Show("Guest updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Updated guest '{guest.FirstName} {guest.LastName}' (ID: {selectedGuestId})");
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await Logs.LogErrorAsync($"Guest validation error: {result}");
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
                cbGender.Focus();
                Functions.Shake(this);
            }
            catch (PhoneNumberException ex)
            {
                await Logs.LogErrorAsync($"Phone validation error: {ex.Message}");
                lblPhone.Visible = true;
                lblPhone.Text = ex.Message;
                txtPhone.Focus();
                Functions.Shake(this);
            }
            catch(EmergencyException ex)
            {
                await Logs.LogErrorAsync($"Emergency contact validation error: {ex.Message}");
                lblEmergency.Visible = true;
                lblEmergency.Text = ex.Message;
                txtEmergency.Focus();
                Functions.Shake(this);
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Unexpected error saving guest: {ex.Message}");
                Functions.Shake(this);
                MessageBox.Show(ex.Message);
            }

        }
        private void btnCancel_Click(object sender, EventArgs e) { this.Close(); }
        #endregion

        
    }
}
