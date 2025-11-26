using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Billing
{
    public partial class FormBillingPayments : KryptonForm
    {
        private int reservationId = 0;
        private int billingId = 0;
        private DataTable billingTable;
        private DataTable paymentsTable;
        public FormBillingPayments()
        {
            InitializeComponent();
            btnCharge.Visible = false;
            //btnExportExcel.Visible = false;
            btnExportPDF.Visible = false;
        }
        public FormBillingPayments(int reservationId) : this() { this.reservationId = reservationId; }
        private async void FormBillingPayments_Load(object sender, EventArgs e)
        {
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Opened Billing and Payment Management");
            if (reservationId > 0) LoadReservationBilling(reservationId);
            else await LoadActiveReservations();
        }

        private async Task LoadActiveReservations()
        {
            BillingController billingController = new BillingController();
            cbReservation.Items.Clear();
            billingTable = await billingController.GetAllActiveReservations();

            if(billingTable != null && billingTable.Rows.Count > 0)
            {
                cbReservation.DataSource = billingTable;
                ClearReservationInto();
                ClearFields();
                cbReservation.DisplayMember = "DisplayText";
                cbReservation.ValueMember = "ReservationID";
                cbReservation.SelectedIndex = -1;

                await Logs.LogInformationAsync($"Loaded {billingTable.Rows.Count} active reservations for billing");
            }
            else
            {
                cbReservation.DataSource = null;
                ClearReservationInto();
                ClearFields();
                await Logs.LogWarningAsync("No active reservations found for billing");
            }
        }
        private async void btnSelectReservation_Click(object sender, EventArgs e)
        {
            FormSelectReservationBilling fsrb = new FormSelectReservationBilling();
            if(fsrb.ShowDialog() == DialogResult.OK && fsrb.ReservationId > 0)
            {
                cbReservation.SelectedValue = fsrb.ReservationId;
                await UpdateBilingInfo(fsrb.ReservationId);
                await Logs.LogInformationAsync($"Reservation ID: {fsrb.ReservationId} selected via dialog");
            }
        }

        private async Task UpdateBilingInfo(int reservationId)
        {
            BillingController billingController = new BillingController();
            try
            {
                if(cbReservation.SelectedIndex >= 0 && billingTable != null && cbReservation.SelectedItem != null)
                {
                    DataRowView selectedRow = (DataRowView)cbReservation.SelectedItem;

                    if (selectedRow != null)
                    {
                        DataTable reservationDetails = await billingController.GetReservationDetails(reservationId);
                        if (reservationDetails.Rows.Count > 0)
                        {
                            DataRow row = reservationDetails.Rows[0];
                            lblGuestValue.Text = $"{row["GuestName"]}";
                            lblRoomValue.Text = $"{row["RoomNumber"]}";
                            lblCheckInValue.Text = $"{Convert.ToDateTime(row["CheckInDate"]):MMMM dd, yyyy}";
                            lblCheckOutValue.Text = $"{Convert.ToDateTime(row["CheckOutDate"]):MMMM dd, yyyy}";
                            lblStatusValue.Text = $"{row["Status"]}";
                        }
                        else ClearReservationInto();

                        billingTable = await billingController.GetBillingItems(reservationId);
                        if (billingTable == null) billingTable = new DataTable();
                        dgvBillingItems.DataSource = billingTable;

                        paymentsTable = await billingController.GetPaymentHistory(reservationId);
                        if (paymentsTable == null) paymentsTable = new DataTable();
                        dgvPaymentHistory.DataSource = paymentsTable;

                        SetupDataGridViews();
                        UpdateTotals();
                    }
                    else
                    {
                        ClearReservationInto();
                        ClearFields();
                    }
                }
                else
                {
                    ClearReservationInto();
                    ClearFields();
                }
            }catch(Exception ex)
            {
                MessageBox.Show($"An error occurred while updating billing info: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error updating billing info: {ex.Message}");
            }
        }
        private void SetupDataGridViews()
        {
            // Setup Billing Grid
            dgvBillingItems.ReadOnly = true;
            dgvBillingItems.AllowUserToAddRows = false;
            dgvBillingItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBillingItems.MultiSelect = true;
            if (dgvBillingItems.Columns.Count > 0)
            {
                dgvBillingItems.Columns["BillingID"].Visible = false;
                dgvBillingItems.Columns["ServiceDate"].HeaderText = "Date";
                dgvBillingItems.Columns["Description"].HeaderText = "Description";
                dgvBillingItems.Columns["Amount"].HeaderText = "Amount";
                dgvBillingItems.Columns["BillingStatus"].HeaderText = "Status";

                dgvBillingItems.Columns["ServiceDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                dgvBillingItems.Columns["Amount"].DefaultCellStyle.Format = "C2";
                dgvBillingItems.Columns["Amount"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("fil-PH");
                dgvBillingItems.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                Functions.BillingGridColorSetter(dgvBillingItems);
                Functions.AutoSizeColumnToFitEqually(dgvBillingItems);

            }

            // Setup Payments Grid
            dgvPaymentHistory.ReadOnly = true;
            dgvPaymentHistory.AllowUserToAddRows = false;
            dgvPaymentHistory.MultiSelect = false;
            if (dgvPaymentHistory.Columns.Count > 0)
            {
                dgvPaymentHistory.Columns["PaymentID"].Visible = false;
                dgvPaymentHistory.Columns["PaymentDate"].HeaderText = "Date";
                dgvPaymentHistory.Columns["BillingItem"].HeaderText = "Billing Item";
                dgvPaymentHistory.Columns["AmountPaid"].HeaderText = "Amount";
                dgvPaymentHistory.Columns["PaymentMethod"].HeaderText = "Method";

                dgvPaymentHistory.Columns["PaymentDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                dgvPaymentHistory.Columns["AmountPaid"].DefaultCellStyle.Format = "C2";
                dgvPaymentHistory.Columns["AmountPaid"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("fil-PH");
                dgvPaymentHistory.Columns["AmountPaid"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvPaymentHistory.Columns["ReferenceNumber"].HeaderText = "Ref. #";
                Functions.AutoSizeColumnToFitEqually(dgvPaymentHistory);
            }
        }
        private void ClearReservationInto()
        {
            lblGuestValue.Text = "-";
            lblRoomValue.Text = "-";
            lblCheckInValue.Text = "-";
            lblCheckOutValue.Text = "-";
            lblStatusValue.Text = "-";
        }
        private void ClearFields()
        {
            lblTotalChargesValue.Text = "₱0.00";
            lblTotalPaidValue.Text = "₱0.00";
            lblTotalBalanceValue.Text = "₱0.00";
        }
        private void UpdateTotals()
        {
            decimal totalCharges = 0;
            decimal totalPaid = 0;

            if (billingTable != null)
            {
                foreach (DataRow row in billingTable.Rows)
                    totalCharges += Convert.ToDecimal(row["Amount"]);

            }

            if (paymentsTable != null)
            {
                foreach (DataRow row in paymentsTable.Rows)
                    totalPaid += Convert.ToDecimal(row["AmountPaid"]);
            }

            decimal balance = totalCharges - totalPaid;

            var phCulture = new CultureInfo("fil-PH");
            lblTotalChargesValue.Text = totalCharges.ToString("C2", phCulture);
            lblTotalPaidValue.Text = totalPaid.ToString("C2", phCulture);
            lblTotalBalanceValue.Text = balance.ToString("C2", phCulture);

            if (balance > 0) lblTotalBalanceValue.ForeColor = Color.Red; 
            else if (balance < 0) lblTotalBalanceValue.ForeColor = Color.Blue;
            else lblTotalBalanceValue.ForeColor = Color.Green;
            

            // enable/disable payment button based on balance
            processPaymentToolStripMenuItem.Enabled = balance > 0 && reservationId > 0;
        }
        private async void LoadReservationBilling(int reservationId)
        {
            BillingController billingController = new BillingController();
            try
            {
                if (!billingController.ValidateReservationId(reservationId)) return;
                await LoadActiveReservations();
                cbReservation.SelectedValue = reservationId;
                await UpdateBilingInfo(reservationId);
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred while loading reservation billing: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"An error occurred while loading reservation billing: ID: {reservationId}: {ex.Message}");
            }
        }

        private async void processPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BillingController billingController = new BillingController();
            try
            {
                if (!billingController.ValidteRow(dgvBillingItems.CurrentRow)) return;

                if(dgvBillingItems.SelectedRows.Count == 1)
                {
                    int billingId = Convert.ToInt32(dgvBillingItems.CurrentRow.Cells["BillingID"].Value);
                    decimal amount = Convert.ToDecimal(dgvBillingItems.CurrentRow.Cells["Amount"].Value);
                    string description = dgvBillingItems.CurrentRow.Cells["Description"].Value?.ToString();

                    FormPayment formPayment = new FormPayment(billingId, amount, description);
                    if (formPayment.ShowDialog() == DialogResult.OK)
                    {
                        await UpdateBilingInfo(reservationId);
                        await Logs.LogInformationAsync($"Processed payment for Billing ID: {billingId}, Amount: ₱{amount:N2}");
                        MessageBox.Show("Payment processed successfully!", "Payment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    List<BillingPaymentItem> billingPaymentItems = new List<BillingPaymentItem>();
                    decimal totalBatchAmount = 0;
                    var desc = new StringBuilder();
                    foreach (DataGridViewRow row in dgvBillingItems.SelectedRows)
                    {
                        if (row.Cells["BillingStatus"].Value?.ToString() == "Unpaid")
                        {
                            billingPaymentItems.Add(new BillingPaymentItem
                            {
                                BillingID = Convert.ToInt32(row.Cells["BillingID"].Value),
                                Amount = Convert.ToDecimal(row.Cells["Amount"].Value)
                            });
                            desc.AppendLine(row.Cells["Description"].Value?.ToString());
                            totalBatchAmount += Convert.ToDecimal(row.Cells["Amount"].Value);
                        }
                        
                    }
                    FormPayment formPayment = new FormPayment(billingPaymentItems, totalBatchAmount, desc.ToString());
                    if (formPayment.ShowDialog() == DialogResult.OK)
                    {
                        await UpdateBilingInfo(reservationId);
                        await Logs.LogInformationAsync($"Processed batch payment for {billingPaymentItems.Count} items. Total Amount: ₱{totalBatchAmount:N2}");
                        MessageBox.Show("Batch payment processed successfully!", "Payment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    billingPaymentItems.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while processing payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"An error occurred while processing payment: {ex.Message}");
            }
        }

        private async void btnCharge_Click(object sender, EventArgs e)
        {
            FormAddCharge fam = new FormAddCharge(reservationId);
            if (fam.ShowDialog() == DialogResult.OK)
            {
                await UpdateBilingInfo(reservationId);
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Added charge to Reservation ID: {reservationId}");
            }
        }

        private async void cbReservation_SelectedIndexChanged(object sender, EventArgs e) 
        {
            if (cbReservation.SelectedValue != null && cbReservation.SelectedValue is int)
            {
                reservationId = (int)cbReservation.SelectedValue;
                await UpdateBilingInfo(reservationId);
                btnCharge.Visible = true;
                //btnExportExcel.Visible = true;
                btnExportPDF.Visible = true;
            }
        }

        private void dgvBillingItems_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView dgv = sender as KryptonDataGridView;
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                //dgv.ClearSelection();
                //dgv.Rows[e.RowIndex].Selected = true;
                //dgv.CurrentCell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
                DataGridViewRow clickedRow = dgv.Rows[e.RowIndex];
                if (!clickedRow.Selected)
                {
                    dgv.ClearSelection();
                    clickedRow.Selected = true;
                    dgv.CurrentCell = clickedRow.Cells[e.ColumnIndex];
                }
                bool hasUnpaidItems = false;
                foreach (DataGridViewRow row in dgv.SelectedRows)
                {
                    if (row.Cells["BillingStatus"].Value.ToString().Equals("Unpaid"))
                    {
                        hasUnpaidItems = true;
                        break;
                    }
                }
                if (hasUnpaidItems)
                    processPaymentToolStripMenuItem.Visible = true;
                else
                    processPaymentToolStripMenuItem.Visible = false;

                //if (!dgv.Rows[e.RowIndex].Cells["BillingStatus"].Value.ToString().Equals("Unpaid")) processPaymentToolStripMenuItem.Visible = false;
                //else processPaymentToolStripMenuItem.Visible = true;
                cmsBillingItems.Show(Cursor.Position);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            BillingController billingController = new BillingController();
            if (!billingController.ValidateReservationId(reservationId)) return;
            Functions.ExportToPdfBilling(
                reservationId,
                this.Cursor,
                lblGuestValue.Text,
                lblRoomValue.Text,
                lblCheckInValue.Text,
                lblCheckOutValue.Text,
                lblStatusValue.Text,
                billingTable,
                paymentsTable,
                lblTotalChargesValue.Text,
                lblTotalPaidValue.Text,
                lblTotalBalanceValue.Text
                );
        }

        //private void btnExportExcel_Click(object sender, EventArgs e)
        //{
        //    BillingController billingController = new BillingController();
        //    if (!billingController.ValidateReservationId(reservationId)) return;
        //    Functions.ExportToExcelBilling(
        //        reservationId,
        //        this.Cursor,
        //        lblGuestValue.Text,
        //        lblRoomValue.Text,
        //        lblCheckInValue.Text,
        //        lblCheckOutValue.Text,
        //        lblStatusValue.Text,
        //        billingTable,
        //        paymentsTable,
        //        lblTotalChargesValue.Text,
        //        lblTotalPaidValue.Text,
        //        lblTotalBalanceValue.Text
        //        );
        //}
    }
}
