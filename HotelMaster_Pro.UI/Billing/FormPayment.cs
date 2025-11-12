using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;

namespace HotelMaster_Pro.UI.Billing
{
    public partial class FormPayment : KryptonForm
    {
        private int billingId;
        private decimal amount;
        private string description;

        public FormPayment(int billingId, decimal amount, string description)
        {
            this.billingId = billingId;
            this.amount = amount;
            this.description = description;
            InitializeComponent();
        }

        private async void btnProcess_Click(object sender, EventArgs e)
        {
            PaymentController paymentController = new PaymentController();
            try
            {
                if (!paymentController.ValidatePayment(amount, numAmountToPay.Value, numPaymentReceived.Value)) return;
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

                bool isComplete = await paymentController.ProcessPayment(billingId, numAmountToPay.Value, cmbPaymentMethod.Text);
                if (isComplete)
                {
                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Processed payment for Billing ID {billingId}, Amount: ₱{numAmountToPay.Value:N2}, Method: {cmbPaymentMethod.Text}");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while processing the payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error processing payment for Billing ID {billingId}: {ex}");
            }
        }

        private void LoadComponents()
        {
            lblPayingFor.Text = $"Paying for: {description}";
            lblAmountDue.Text = $"Amount Due: ₱{amount:N2}";
            numPaymentReceived.Value = amount;
            //numPaymentReceived.Select(0, numPaymentReceived.Value.ToString().Length);

            numAmountToPay.Maximum = amount * 2;
            numAmountToPay.Value = amount;

            CalculateChange();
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
    }
}
