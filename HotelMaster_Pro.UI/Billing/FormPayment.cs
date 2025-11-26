using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Billing
{
    public partial class FormPayment : KryptonForm
    {
        private int billingId;
        private decimal amount;
        private string description;
        private List<BillingPaymentItem> _batchItems;
        private bool _isBatchMode = false;

        public FormPayment(int billingId, decimal amount, string description)
        {
            this.billingId = billingId;
            this.amount = amount;
            this.description = description;
            InitializeComponent();
        }
        public FormPayment(List<BillingPaymentItem> items, decimal totalAmount, string description)
        {
            this._batchItems = items;
            this.amount = totalAmount;
            this.description = description;
            this._isBatchMode = true;
            InitializeComponent();
        }

        private async void btnProcess_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            btnProcess.Enabled = false;
            btnCancel.Enabled = false;
            btnProcess.Visible = false;
            btnCancel.Visible = false;
            PaymentController paymentController = new PaymentController();
            try
            {
                if (!paymentController.ValidatePayment(amount, numAmountToPay.Value, numPaymentReceived.Value, cmbPaymentMethod.Text, txtReference.Text.Trim())) return;
                if (_isBatchMode && numAmountToPay.Value != amount)
                {
                    MessageBox.Show("Partial payments are not allowed for batch transactions. Please pay the full amount or select bills individually.",
                        "Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numAmountToPay.Value = amount;
                    return;
                }
                decimal change = numPaymentReceived.Value - numAmountToPay.Value;
                if (change > 0)
                {
                    DialogResult result = MessageBox.Show(
                        $"Payment Received: ₱{numPaymentReceived.Value:N2}\n" +
                        $"Amount to Pay: ₱{numAmountToPay.Value:N2}\n" +
                        $"Change to Give: ₱{change:N2}\n\n" +
                        "Confirm payment processing?",
                        "Confirm Payment with Change",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.No) return;
                }

                bool isComplete = false;
                if (_isBatchMode)
                {
                    isComplete = await paymentController.ProcessMultiplePayment(_batchItems, cmbPaymentMethod.Text, this.Cursor, txtReference.Text.Trim());

                    if (isComplete)
                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Processed batch payment for {_batchItems.Count} items. Total: ₱{numAmountToPay.Value:N2}");
                }
                else
                {
                    isComplete = await paymentController.ProcessPayment(billingId, numAmountToPay.Value, cmbPaymentMethod.Text, this.Cursor, txtReference.Text.Trim());

                    if (isComplete)
                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Processed payment for Billing ID {billingId}, Amount: ₱{numAmountToPay.Value:N2}");
                }
                if (isComplete)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while processing the payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error processing payment for Billing ID {billingId}: {ex}");
            }
            finally
            {
                btnProcess.Enabled = true;
                btnCancel.Enabled = true;
                btnProcess.Visible = true;
                btnCancel.Visible = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void LoadComponents()
        {
            txtDescription.Text = $"{description}";
            lblAmountDue.Text = $"Amount Due: ₱{amount:N2}";
            numPaymentReceived.Value = amount;
            //numPaymentReceived.Select(0, numPaymentReceived.Value.ToString().Length);

            numAmountToPay.Maximum = amount * 2;
            numAmountToPay.Value = amount;
            if (_isBatchMode)
            {
                numAmountToPay.Enabled = false;
                txtDescription.Text += $" ({_batchItems.Count} items)";
            }
            cmbPaymentMethod.SelectedIndexChanged += cmbPaymentMethod_SelectedIndexChanged;
            CalculateChange();
            UpdateReferenceFieldVisibility();
        }
        private void UpdateReferenceFieldVisibility()
        {
            string selectedMethod = cmbPaymentMethod.Text;
            bool requiresReference = (selectedMethod == "Credit Card" || selectedMethod == "Bank Transfer");

            lblReference.Visible = requiresReference;
            txtReference.Visible = requiresReference;

            if (!requiresReference)
            {
                txtReference.Clear();
            }
        }

        private void CalculateChange()
        {
            decimal paymentReceived = numPaymentReceived.Value;
            decimal amountToPay = numAmountToPay.Value;
            decimal change = paymentReceived - amountToPay;

            if (change >= 0)
            {
                lblChange.Text = $"Change: ₱{change:N2}";
                lblChange.ForeColor = change > 0 ? Color.Green : Color.Black;
            }
            else
            {
                lblChange.Text = $"Insufficient: ₱{Math.Abs(change):N2}";
                lblChange.ForeColor = Color.Red;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void numPaymentReceived_ValueChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }

        private void numAmountToPay_ValueChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }

        private void FormPayment_Load(object sender, EventArgs e)
        {
            LoadComponents();
        }

        private void cmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateReferenceFieldVisibility();
        }
    }
}
