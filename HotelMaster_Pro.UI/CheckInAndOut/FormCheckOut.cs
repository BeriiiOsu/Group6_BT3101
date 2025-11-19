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
    public partial class FormCheckOut : KryptonForm
    {
        private DataTable checkOutTable;
        private int selectedReservationId = 0;
        public FormCheckOut()
        {
            InitializeComponent();
        }

        private async void FormCheckOut_Load(object sender, EventArgs e)
        {
            await LoadCheckOuts();
        }

        private async Task LoadCheckOuts()
        {
            CheckOutController checkOutController = new CheckOutController();
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text)) checkOutTable = await checkOutController.GetAllCheckOuts();
                else checkOutTable = await checkOutController.GetSearchCheckOuts(txtSearch.Text);
                    checkOutTable.Columns.Add("Balance", typeof(decimal));
                foreach (DataRow row in checkOutTable.Rows)
                {
                    decimal totalBill = Convert.ToDecimal(row["TotalBill"]);
                    decimal totalPaid = Convert.ToDecimal(row["TotalPaid"]);
                    row["Balance"] = totalBill - totalPaid;
                }
                dgvCheckOutList.DataSource = checkOutTable;
                SetupCheckOutGrid();
                lblTotalCheckOuts.Text = $"Pending Check-outs: {checkOutTable.Rows.Count}";

            }catch(Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading check-outs: {ex.Message}");
                MessageBox.Show($"Error loading check-outs: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupCheckOutGrid()
        {
            // Setup Check-Out Grid
            dgvCheckOutList.ReadOnly = true;
            dgvCheckOutList.AllowUserToAddRows = false;
            dgvCheckOutList.MultiSelect = false;
            if (dgvCheckOutList.Columns.Count > 0)
            {
                if (dgvCheckOutList.Columns.Contains("ReservationID"))
                    dgvCheckOutList.Columns["ReservationID"].Visible = false;
                if (dgvCheckOutList.Columns.Contains("GuestName"))
                    dgvCheckOutList.Columns["GuestName"].HeaderText = "Guest Name";
                if (dgvCheckOutList.Columns.Contains("Phone"))
                    dgvCheckOutList.Columns["Phone"].HeaderText = "Phone";
                if (dgvCheckOutList.Columns.Contains("RoomNumber"))
                    dgvCheckOutList.Columns["RoomNumber"].HeaderText = "Room #";
                if (dgvCheckOutList.Columns.Contains("RoomTypeName"))
                    dgvCheckOutList.Columns["RoomTypeName"].HeaderText = "Room Type";
                if (dgvCheckOutList.Columns.Contains("CheckInDate"))
                {
                    dgvCheckOutList.Columns["CheckInDate"].HeaderText = "Check-In";
                    dgvCheckOutList.Columns["CheckInDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                }
                if (dgvCheckOutList.Columns.Contains("CheckOutDate"))
                {
                    dgvCheckOutList.Columns["CheckOutDate"].HeaderText = "Check-Out";
                    dgvCheckOutList.Columns["CheckOutDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                }
                if (dgvCheckOutList.Columns.Contains("Nights"))
                    dgvCheckOutList.Columns["Nights"].HeaderText = "Nights";
                if (dgvCheckOutList.Columns.Contains("TotalBill"))
                {
                    dgvCheckOutList.Columns["TotalBill"].HeaderText = "Total Bill";
                    dgvCheckOutList.Columns["TotalBill"].DefaultCellStyle.Format = "C2";
                    dgvCheckOutList.Columns["TotalBill"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");
                }
                if (dgvCheckOutList.Columns.Contains("TotalPaid"))
                {
                    dgvCheckOutList.Columns["TotalPaid"].HeaderText = "Paid";
                    dgvCheckOutList.Columns["TotalPaid"].DefaultCellStyle.Format = "C2";
                    dgvCheckOutList.Columns["TotalPaid"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");
                }
                if (dgvCheckOutList.Columns.Contains("Balance"))
                {
                    dgvCheckOutList.Columns["Balance"].HeaderText = "Balance";
                    dgvCheckOutList.Columns["Balance"].DefaultCellStyle.Format = "C2";
                    dgvCheckOutList.Columns["Balance"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");

                }
                if (dgvCheckOutList.Columns.Contains("Status"))
                    dgvCheckOutList.Columns["Status"].Visible = false;

                Functions.AutoSizeColumnToFitEqually(dgvCheckOutList);
                Functions.CheckOutGridColorSetter(dgvCheckOutList);
            }
        }

        private void dgvCheckOutList_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.CheckOutGridColorSetter(dgvCheckOutList); }

        private void dgvCheckOutList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView dgv = sender as KryptonDataGridView;
            if(e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv.ClearSelection();
                dgv.Rows[e.RowIndex].Selected = true;
                dgv.CurrentCell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
                Functions.CheckOutGridColorSetter(dgvCheckOutList);

                selectedReservationId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ReservationID"].Value);
                cmsRightClick.Show(Cursor.Position);
            }
        }

        private async void processToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckOutController checkOutController = new CheckOutController();
            try
            {
                if (!checkOutController.CheckDataGrid(dgvCheckOutList.CurrentRow)) { return; }

                selectedReservationId = Convert.ToInt32(dgvCheckOutList.CurrentRow.Cells["ReservationID"].Value);
                var guestName = dgvCheckOutList.CurrentRow.Cells["GuestName"].Value.ToString();
                var roomNumber = dgvCheckOutList.CurrentRow.Cells["RoomNumber"].Value.ToString();
                decimal balance = Convert.ToDecimal(dgvCheckOutList.CurrentRow.Cells["Balance"].Value);

                if (!checkOutController.CheckBalance(balance))
                {
                    if (! await checkOutController.ProcessCheckOut(selectedReservationId, guestName, roomNumber)) return;
                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Checked out reservation #{selectedReservationId} - Guest: {guestName}, Room: {roomNumber}");
                    MessageBox.Show($"Check-out successful!\n\nGuest: {guestName}\nRoom: {roomNumber}\n\n" + 
                        "Room is now available for cleaning.", "Check-Out Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCheckOuts();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error processing check-out: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error processing check-out for ReservationID {selectedReservationId}: {ex.Message}");
                return;
            }
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e) { await LoadCheckOuts(); }

        private async void viewBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckOutController checkOutController = new CheckOutController();
            try
            {
                if (!checkOutController.ValidateRow(dgvCheckOutList.CurrentRow)) return;

                //FormBillingPayments formBillingPayments = new FormBillingPayments(selectedReservationId);

                //FormMain mainForm = Application.OpenForms.OfType<FormMain>().FirstOrDefault();
                FormMain mainForm = this.ParentForm as FormMain;
                mainForm.OpenBillingFormWithReservationId(selectedReservationId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error validating selected row: {ex.Message}");
                await Logs.LogErrorAsync($"Error validating selected row: {ex.Message}");
            }
        }

        private async void addServiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckOutController checkOutController = new CheckOutController();
            try
            {
                if (!checkOutController.ValidateRow(dgvCheckOutList.CurrentRow)) return;

                string guestName = dgvCheckOutList.CurrentRow.Cells["GuestName"].Value.ToString();
                FormAddServiceCharge formAddService = new FormAddServiceCharge(selectedReservationId, guestName);
                if (formAddService.ShowDialog() == DialogResult.OK) MessageBox.Show("Service added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCheckOuts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error occurred: {ex.Message}");
                await Logs.LogErrorAsync($"Error occurred: {ex.Message}");
            }
        }

        private async void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var sb = Functions.CopyToClipboard(dgvCheckOutList);
                if (sb.Length > 0)
                {
                    Clipboard.SetText(sb.ToString());
                    MessageBox.Show("Row data has been copied to the clipboard.", "Copy Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (dgvCheckOutList.CurrentRow != null)
                    {
                        await Logs.LogUserActivityAsync(
                            SessionManager.CurrentUser.username,
                            $"Copied guest '{dgvCheckOutList.CurrentRow.Cells["FirstName"].Value} {dgvCheckOutList.CurrentRow.Cells["LastName"].Value}' details to clipboard"
                        );
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Please select a row to copy.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
