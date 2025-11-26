using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions.ServiceForm;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Services
{
    public partial class FormAddService : KryptonForm
    {
        public int selectedServiceId { get; set; }
        public DataGridViewRow ServiceDataRow { get; set; }
        public FormAddService()
        {
            InitializeComponent();
        }

        private void FormAddService_Load(object sender, EventArgs e)
        {
            if(selectedServiceId > 0 && ServiceDataRow != null)
            {
                lblHeader.Text = "Edit Service";
                DisplayServiceDetails(this.ServiceDataRow);
            }
            else
            {
                lblHeader.Text = "Add Service";
                ClearForms();
            }
        }

        private void DisplayServiceDetails(DataGridViewRow serviceDataRow)
        {
            if (serviceDataRow == null) return;
            if (selectedServiceId == 0) throw new Exception();
            try
            {
                selectedServiceId = Convert.ToInt32(serviceDataRow.Cells["ServiceID"].Value);
                txtServiceName.Text = serviceDataRow.Cells["ServiceName"].Value?.ToString() ?? "";
                txtServiceCategory.Text = serviceDataRow.Cells["ServiceCategory"].Value?.ToString() ?? "";
                txtDescription.Text = serviceDataRow.Cells["Description"].Value?.ToString() ?? "";
                numPrice.Value = Convert.ToDecimal(serviceDataRow.Cells["Price"].Value);
                string status = serviceDataRow.Cells["ServiceStatus"].Value?.ToString();
                if (!string.IsNullOrEmpty(status))
                    cmbStatus.Text = status;
                else
                    cmbStatus.Text = "Available";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying service details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void ClearForms()
        {
            txtServiceCategory.Text = string.Empty;
            txtDescription.Text = string.Empty;
            numPrice.Value = 0;
            cmbStatus.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }

        private async void btnAddService_Click(object sender, EventArgs e)
        {
            ServiceController serviceController = new ServiceController();
            ServiceModel newService = new ServiceModel
            {
                ServiceID = selectedServiceId,
                ServiceName = txtServiceName.Text,
                ServiceCategory = txtServiceCategory.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Price = numPrice.Value,
                ServiceStatus = cmbStatus.Text
            };
            try
            {
                if (serviceController.ValidateService(newService))
                {
                    switch (await serviceController.SaveService(newService))
                    {
                        case "Added":
                            MessageBox.Show("Service added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForms();
                            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Added new service '{newService.ServiceName}' (ID: {newService.ServiceID})");
                            this.Close();
                            break;
                        case "Updated":
                            MessageBox.Show("Service updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForms();
                            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Updated service '{newService.ServiceName}' (ID: {newService.ServiceID})");
                            this.Close();
                            break;
                    }
                }
            }
            catch (ServiceEmptyException ex)
            {
                await Logs.LogErrorAsync("Service Validation Error: Service name is required.");
                txtServiceCategory.Focus();
                Functions.Shake(this);
            }
            catch (ServicePriceInvalidException ex)
            {
                await Logs.LogErrorAsync("Service Validation Error: Service price must be greater than zero.");
                numPrice.Focus();
                Functions.Shake(this);
            }
            catch (ServiceNullException ex)
            {
                await Logs.LogErrorAsync("Service Validation Error: Service details cannot be null.");
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Shake(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving service details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync("Error saving service details: " + ex.Message);
                Functions.Shake(this);
            }
        }
    }
}
