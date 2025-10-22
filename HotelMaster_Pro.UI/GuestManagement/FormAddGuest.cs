using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using HotelMaster_Pro.Model.Constants;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Linq;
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
            if (selectedGuestId > 0 && GuestDataRow != null) DisplayGuestDetails(this.GuestDataRow);
            else ClearForms();
        }
        private void LoadGuestManagement()
        {
            cbSex.Items.AddRange(new string[] { "Male", "Female" });
            cbPhone.SuspendLayout();
            var countryList = CountryData.AllCountries
                                .Select(country => $"{country.Name} {country.PhoneCode}")
                                .ToArray();
            cbPhone.Items.AddRange(countryList);
            cbPhone.ResumeLayout();
            cbPhone.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            dpDateBirth.MaxDate = legalAge;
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
                txtMiddleName.Text = row.Cells["MiddleName"].Value?.ToString() ?? "";
                txtLastName.Text = row.Cells["LastName"].Value?.ToString() ?? "";

                if (row.Cells["DateOfBirth"].Value != DBNull.Value)
                    dpDateBirth.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
                else
                    dpDateBirth.Value = DateTime.Today.AddYears(-25);

                string sexValue = row.Cells["Sex"].Value?.ToString() ?? "";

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
        private void cbPhone_SelectedIndexChanged(object sender, EventArgs e) { lblPhone.Visible = false; }
        private void txtPhone_TextChanged(object sender, EventArgs e) { lblPhone.Visible = false; }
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
                    this.Close();
                }
                else if (result == "Updated")
                {
                    //updated
                    MessageBox.Show("Guest updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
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
                if (ex.Message.Equals("Phone number is required!") || ex.Message.Equals("Phone number must contain only digits."))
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
        private void btnCancel_Click(object sender, EventArgs e) { this.Close(); }
        #endregion

    }
}
