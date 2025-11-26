using HotelMaster_Pro.Model;
using iTextSharp.text;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.Common.Utilities
{
    public static class Functions
    {

        private const int WM_NCLBUTTONDBLCLK = 0x00A3;
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_MOVE = 0xF010;
        private const int SC_RESTORE = 0xF120;
        public static void Shake(Form uiForm)
        {
            if (uiForm == null) return;

            Cursor.Current = Cursors.WaitCursor;

            var originalLocation = uiForm.Location;
            var random = new Random(1337);
            const int amplitude = 10;
            const int shakeCount = 10;
            const int delay = 5;

            for (int i = 0; i < shakeCount; i++)
            {
                int offsetX = random.Next(-amplitude, amplitude);
                int offsetY = random.Next(-amplitude, amplitude);
                uiForm.Location = new Point(originalLocation.X + offsetX, originalLocation.Y + offsetY);
                Thread.Sleep(delay);
            }

            uiForm.Location = originalLocation;
            Cursor.Current = Cursors.Default;
        }
        public static void GridSearch(DataGridView gridView, string searchValue)
        {
            if (gridView.DataSource == null || string.IsNullOrWhiteSpace(searchValue))
                return;

            DataTable tmp = gridView.DataSource as DataTable;

            var filters = new List<string>();

            foreach (DataGridViewColumn column in gridView.Columns)
                if (column.ValueType == typeof(string))
                    filters.Add($"[{column.Name}] LIKE '%{searchValue}%'");

            tmp.DefaultView.RowFilter = string.Join(" OR ", filters);
            gridView.ClearSelection();
        }
        public static bool HandleWndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_NCLBUTTONDBLCLK:
                    return true;
                case WM_SYSCOMMAND:
                    int command = m.WParam.ToInt32() & 0xfff0;
                    if (command == SC_MOVE || command == SC_RESTORE) return true;
                    break;
            }
            return false;
        }
        public static StringBuilder CopyToClipboard(DataGridView dgvGuestList)
        {
            if (dgvGuestList.CurrentRow == null) throw new InvalidOperationException("No row selected in DataGridView.");
            var sb = new StringBuilder();
            DataGridViewRow selectedRow = dgvGuestList.CurrentRow;

            foreach (DataGridViewColumn column in dgvGuestList.Columns)
            {
                if (column.Visible)
                {
                    string headerText = column.HeaderText;
                    object cellValue = selectedRow.Cells[column.Index].Value;
                    string valueString = "";

                    if (cellValue != null && cellValue != DBNull.Value)
                    {
                        if (column.ValueType == typeof(DateTime))
                            valueString = Convert.ToDateTime(cellValue).ToString("MM/dd/yyyy");
                        else
                            valueString = cellValue.ToString();
                    }
                    sb.AppendLine($"{headerText}: {valueString}");
                }
            }
            return sb;
        }
        public static void AutoSizeColumnToFit(DataGridView dataGridView)
        {
            if (dataGridView == null || dataGridView.ColumnCount == 0) return;

            dataGridView.AllowUserToResizeColumns = true;

            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                if (column.Visible) column.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            DataGridViewColumn lastVisibleColumn = null;
            for (int i = dataGridView.Columns.Count - 1; i >= 0; i--)
            {
                if (dataGridView.Columns[i].Visible)
                {
                    lastVisibleColumn = dataGridView.Columns[i];
                    break;
                }
            }

            if (lastVisibleColumn != null)
            {
                lastVisibleColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                lastVisibleColumn.MinimumWidth = 100;
            }
        }
        public static void RoomDataGridViewColorSetter(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                StringBuilder status = new StringBuilder();
                status.Append(row.Cells["Status"].Value?.ToString());
                switch (status.ToString())
                {
                    case "Available":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                        break;
                    case "Occupied":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
                        break;
                    case "Maintenance":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightSalmon;
                        break;
                }
            }
        }
        public static void ReservationDataGridViewColorSetter(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                StringBuilder status = new StringBuilder();
                status.Append(row.Cells["Status"].Value?.ToString());
                switch (status.ToString())
                {
                    case "Pending":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                        break;
                    case "Confirmed":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                        break;
                    case "CheckedIn":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
                        break;
                    case "Cancelled":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.Pink;
                        break;
                    case "CheckedOut":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                        break;
                }
            }
        }
        public static void AutoSizeColumnToFitEqually(DataGridView dataGridView, int minColumnWidth = 80)
        {
            if (dataGridView == null || dataGridView.ColumnCount == 0) return;

            dataGridView.AllowUserToResizeColumns = false;
            dataGridView.ScrollBars = ScrollBars.Vertical;

            int visibleColumnCount = 0;
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                if (column.Visible)
                    visibleColumnCount++;
            }

            if (visibleColumnCount == 0) return;

            int availableWidth = dataGridView.ClientSize.Width;

            if (dataGridView.RowCount > 0)
            {
                int totalHeight = dataGridView.ColumnHeadersHeight +
                                 (dataGridView.RowCount * dataGridView.RowTemplate.Height);
                if (totalHeight > dataGridView.ClientSize.Height)
                    availableWidth -= SystemInformation.VerticalScrollBarWidth;
            }

            int columnWidth = Math.Max(minColumnWidth, availableWidth / visibleColumnCount);

            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                if (column.Visible)
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    column.Width = columnWidth;
                    column.Resizable = DataGridViewTriState.False;
                }
            }

            dataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }
        public static void AutoSizeColumnToFitEquallyResizable(DataGridView dataGridView, int minColumnWidth = 80)
        {
            if (dataGridView == null || dataGridView.ColumnCount == 0) return;

            dataGridView.AllowUserToResizeColumns = true;
            dataGridView.ScrollBars = ScrollBars.Both;

            int visibleColumnCount = 0;
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                if (column.Visible)
                    visibleColumnCount++;
            }

            if (visibleColumnCount == 0) return;

            int fillWeight = 100 / visibleColumnCount;

            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                if (column.Visible)
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    column.FillWeight = fillWeight;
                    column.MinimumWidth = minColumnWidth;
                    column.Resizable = DataGridViewTriState.True;
                }
            }

            dataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }
        public static void UserDataGridViewColorSetter(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                StringBuilder status = new StringBuilder();
                status.Append(row.Cells["IsActive"].Value?.ToString());
                switch (status.ToString())
                {
                    case "True":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                        break;
                    case "False":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
                        break;
                }
            }
        }
        public static void OccupiedRoomsGridColorSetter(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();
                switch (status)
                {
                    case "Confirmed":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                        break;
                    case "CheckedIn":
                    case "Checked-In":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
                        break;
                }
            }
        }
        public static void CheckInGridColorSetter(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                DateTime checkInDate = Convert.ToDateTime(row.Cells["CheckInDate"].Value).Date;
                DateTime today = DateTime.Today;
                if (checkInDate == today) row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen; 
                else if (checkInDate > today) row.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                else row.DefaultCellStyle.BackColor = System.Drawing.Color.LightSalmon;
            }
        }
        public static void CheckOutGridColorSetter(DataGridView dgvCheckOutList)
        {
            foreach (DataGridViewRow row in dgvCheckOutList.Rows)
            {
                DateTime checkOutDate = Convert.ToDateTime(row.Cells["CheckOutDate"].Value);
                decimal balance = Convert.ToDecimal(row.Cells["Balance"].Value);

                if (checkOutDate < DateTime.Today)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightSalmon; // Overdue
                }
                else if (checkOutDate == DateTime.Today)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow; // Today
                }

                if (balance > 0)
                {
                    row.Cells["Balance"].Style.ForeColor = System.Drawing.Color.Red;
                    row.Cells["Balance"].Style.Font = new System.Drawing.Font(dgvCheckOutList.Font, FontStyle.Bold);
                }
            }
        }
        public static void ServiceGridColorSetter(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                string status = row.Cells["ServiceStatus"].Value?.ToString();
                if (status == "Available")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                }
                else if (status == "Unavailable")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.DimGray;
                }
            }
        }
        public static void BillingGridColorSetter(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                string status = row.Cells["BillingStatus"].Value?.ToString();
                if (status == "Unpaid")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightPink;
                }
                else if (status == "Paid")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                }
            }
        }
        public static async void ExportToExcelBilling(
            int reservationId,
            Cursor cursor,
            string lblGuestValue,
            string lblRoomValue,
            string lblCheckInValue,
            string lblCheckOutValue,
            string lblStatusValue,
            DataTable billingTable,
            DataTable paymentsTable,
            string lblTotalChargesValue,
            string lblTotalPaidValue,
            string lblTotalBalanceValue
            )
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"BillingReport_Reservation_{reservationId}_{DateTime.Now:MMMM dd yyyy hh mm tt}.xlsx",
                    Title = "Export Billing Report to Excel"
                };
                if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

                cursor = Cursors.WaitCursor;

                using (var workBook = new ClosedXML.Excel.XLWorkbook())
                {
                    var worksheet = workBook.Worksheets.Add("Billing Report");

                    //Header/Title
                    worksheet.Cell(1, 1).Value = "BILLING AND PAYMENT REPORT";
                    worksheet.Range(1, 1, 1, 6).Merge();
                    worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

                    //generation date
                    worksheet.Cell(2, 1).Value = $"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}";
                    worksheet.Range(2, 1, 2, 6).Merge();
                    worksheet.Cell(2, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

                    int currentRow = 4;

                    // Reservation Information Section
                    worksheet.Cell(currentRow, 1).Value = "RESERVATION INFORMATION";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
                    worksheet.Range(currentRow, 1, currentRow, 2).Merge();
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Reservation Number:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = reservationId.ToString();
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Guest Name:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = lblGuestValue;
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Room Number:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = lblRoomValue;
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Check-In Date:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = lblCheckInValue;
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Check-Out Date:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = lblCheckOutValue;
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Status:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = lblStatusValue;
                    currentRow += 2;

                    // Billing Items Section
                    worksheet.Cell(currentRow, 1).Value = "BILLING ITEMS";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
                    worksheet.Range(currentRow, 1, currentRow, 5).Merge();
                    currentRow++;

                    // Billing Items Headers
                    worksheet.Cell(currentRow, 1).Value = "Date";
                    worksheet.Cell(currentRow, 2).Value = "Description";
                    worksheet.Cell(currentRow, 3).Value = "Amount";
                    worksheet.Cell(currentRow, 4).Value = "Status";
                    worksheet.Range(currentRow, 1, currentRow, 4).Style.Font.Bold = true;
                    worksheet.Range(currentRow, 1, currentRow, 4).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;
                    currentRow++;

                    if (billingTable != null && billingTable.Rows.Count > 0)
                    {
                        foreach (DataRow row in billingTable.Rows)
                        {
                            worksheet.Cell(currentRow, 1).Value = Convert.ToDateTime(row["ServiceDate"]).ToString("MMMM dd, yyyy hh:mm tt");
                            worksheet.Cell(currentRow, 2).Value = row["Description"].ToString();
                            worksheet.Cell(currentRow, 3).Value = Convert.ToDecimal(row["Amount"]);
                            worksheet.Cell(currentRow, 3).Style.NumberFormat.Format = "₱#,##0.00";
                            worksheet.Cell(currentRow, 4).Value = row["BillingStatus"].ToString();

                            // Color coding for status
                            if (row["BillingStatus"].ToString() == "Unpaid")
                                worksheet.Cell(currentRow, 4).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
                            else if (row["BillingStatus"].ToString() == "Paid")
                                worksheet.Cell(currentRow, 4).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGreen;

                            currentRow++;
                        }
                    }
                    else
                    {
                        worksheet.Cell(currentRow, 1).Value = "No billing items found";
                        worksheet.Range(currentRow, 1, currentRow, 4).Merge();
                        currentRow++;
                    }
                    
                    currentRow++;

                    // Payment History Section
                    worksheet.Cell(currentRow, 1).Value = "PAYMENT HISTORY";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
                    worksheet.Range(currentRow, 1, currentRow, 4).Merge();
                    currentRow++;

                    // Payment History Headers
                    worksheet.Cell(currentRow, 1).Value = "Date";
                    worksheet.Cell(currentRow, 2).Value = "Billing Item";
                    worksheet.Cell(currentRow, 3).Value = "Amount";
                    worksheet.Cell(currentRow, 4).Value = "Method";
                    worksheet.Range(currentRow, 1, currentRow, 4).Style.Font.Bold = true;
                    worksheet.Range(currentRow, 1, currentRow, 4).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;
                    currentRow++;

                    if (paymentsTable != null && paymentsTable.Rows.Count > 0)
                    {
                        foreach (DataRow row in paymentsTable.Rows)
                        {
                            worksheet.Cell(currentRow, 1).Value = Convert.ToDateTime(row["PaymentDate"]).ToString("MMMM dd, yyyy hh:mm tt");
                            worksheet.Cell(currentRow, 2).Value = row["BillingItem"].ToString();
                            worksheet.Cell(currentRow, 3).Value = Convert.ToDecimal(row["AmountPaid"]);
                            worksheet.Cell(currentRow, 3).Style.NumberFormat.Format = "₱#,##0.00";
                            worksheet.Cell(currentRow, 4).Value = row["PaymentMethod"].ToString();
                            currentRow++;
                        }
                    }
                    else
                    {
                        worksheet.Cell(currentRow, 1).Value = "No payments recorded";
                        worksheet.Range(currentRow, 1, currentRow, 4).Merge();
                        currentRow++;
                    }

                    currentRow += 2;


                    // Summary Section
                    worksheet.Cell(currentRow, 1).Value = "SUMMARY";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
                    worksheet.Range(currentRow, 1, currentRow, 2).Merge();
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Total Charges:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = lblTotalChargesValue;
                    worksheet.Cell(currentRow, 2).Style.Font.FontSize = 12;
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Total Paid:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = lblTotalPaidValue;
                    worksheet.Cell(currentRow, 2).Style.Font.FontSize = 12;
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Balance:";
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Value = lblTotalBalanceValue;
                    worksheet.Cell(currentRow, 2).Style.Font.FontSize = 12;
                    worksheet.Cell(currentRow, 2).Style.Font.Bold = true;

                    // color code balance
                    decimal balance = decimal.Parse(lblTotalBalanceValue.Replace("₱", "").Replace(",", ""));
                    if (balance > 0)
                        worksheet.Cell(currentRow, 2).Style.Font.FontColor = ClosedXML.Excel.XLColor.Red;
                    else if (balance < 0)
                        worksheet.Cell(currentRow, 2).Style.Font.FontColor = ClosedXML.Excel.XLColor.Blue;
                    else
                        worksheet.Cell(currentRow, 2).Style.Font.FontColor = ClosedXML.Excel.XLColor.Green;

                    // Auto fit columns
                    worksheet.Columns().AdjustToContents();

                    // Save the workbook
                    workBook.SaveAs(saveFileDialog.FileName);
                    Process.Start(saveFileDialog.FileName);
                }
                cursor = Cursors.Default;
                MessageBox.Show("Billing report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Exported billing report to Excel for Reservation ID: {reservationId}");
            }
            catch (Exception ex)
            {
                cursor = Cursors.Default;
                MessageBox.Show($"An error occurred while exporting to Excel: {ex.Message}",  "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error exporting billing report to Excel: {ex.Message}");
            }

        }
        private static string SetPathReservations(string guestName, int reservationId)
        {
            try
            {
                string folderName = ConfigurationManager.AppSettings["ReservationRecords"];

                if (string.IsNullOrEmpty(folderName))
                    folderName = "Reservation_RecordsPDF";
                string projectPath = AppDomain.CurrentDomain.BaseDirectory;

                string saveDirectory = Path.Combine(projectPath, folderName);

                if (!Directory.Exists(saveDirectory))  Directory.CreateDirectory(saveDirectory);
                
                string cleanGuestName = string.Join("_", guestName.Split(Path.GetInvalidFileNameChars()));
                string fileName = $"Reservation_RecordsPDF_{reservationId}_{cleanGuestName}_{DateTime.Now:yyyyMMdd}.pdf";
                return Path.Combine(saveDirectory, fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }
        private static string SetPathBilling(string guestName, int reservationId)
        {
            try
            {
                string folderName = ConfigurationManager.AppSettings["BiilingRecords"];

                if (string.IsNullOrEmpty(folderName))
                    folderName = "Billing_RecordsPDF";
                string projectPath = AppDomain.CurrentDomain.BaseDirectory;

                string saveDirectory = Path.Combine(projectPath, folderName);

                if (!Directory.Exists(saveDirectory)) Directory.CreateDirectory(saveDirectory);

                string cleanGuestName = string.Join("_", guestName.Split(Path.GetInvalidFileNameChars()));
                string fileName = $"Billing_RecordsPDF_{reservationId}_{cleanGuestName}_{DateTime.Now:yyyyMMdd}.pdf";
                return Path.Combine(saveDirectory, fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }
        public static async Task<string> ExportReservationToPdf(
            int reservationId,
            string guestName,
            string roomNumber,
            string roomType,
            string checkIn,
            string checkOut,
            string nights,
            string totalAmount,
            string status,
            string createdBy,
            DataTable companions = null,
            bool openFile = true
            )
        {
            try
            {
                string filePath = SetPathReservations(guestName, reservationId);
                if (string.IsNullOrEmpty(filePath)) return null;

                Cursor.Current = Cursors.WaitCursor;
                await Task.Run(() =>
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        iTextSharp.text.Document document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 30, 30, 40, 40);
                        iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(document, stream);

                        document.Open();

                        //FONTS
                        string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                        iTextSharp.text.pdf.BaseFont baseFont = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                        var titleFont = new iTextSharp.text.Font(baseFont, 22, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.DARK_GRAY);
                        var headerFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.WHITE);
                        var labelFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.GRAY);
                        var contentFont = new iTextSharp.text.Font(baseFont, 11, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
                        var footerFont = new iTextSharp.text.Font(baseFont, 8, iTextSharp.text.Font.ITALIC, iTextSharp.text.BaseColor.GRAY);

                        //HEADER
                        var title = new iTextSharp.text.Paragraph("RESERVATION CONFIRMATION", titleFont)
                        {
                            Alignment = iTextSharp.text.Element.ALIGN_CENTER,
                            SpacingAfter = 20f
                        };
                        document.Add(title);

                        //STATUS BANNER
                        iTextSharp.text.pdf.PdfPTable statusTable = new iTextSharp.text.pdf.PdfPTable(1);
                        statusTable.WidthPercentage = 100;

                        iTextSharp.text.BaseColor statusColor = iTextSharp.text.BaseColor.GRAY;
                        if (status == "Confirmed") statusColor = new iTextSharp.text.BaseColor(34, 139, 34);
                        else if (status == "Pending") statusColor = new iTextSharp.text.BaseColor(255, 140, 0);
                        else if (status == "Cancelled") statusColor = iTextSharp.text.BaseColor.RED;

                        iTextSharp.text.pdf.PdfPCell statusCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(status.ToUpper(), new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.WHITE)));
                        statusCell.BackgroundColor = statusColor;
                        statusCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        statusCell.Padding = 8f;
                        statusCell.Border = 0;
                        statusTable.AddCell(statusCell);
                        document.Add(statusTable);

                        document.Add(new iTextSharp.text.Paragraph("\n"));

                        //DETAILS TABLE
                        var mainTable = new iTextSharp.text.pdf.PdfPTable(2);
                        mainTable.WidthPercentage = 100;
                        mainTable.SetWidths(new float[] { 1f, 1f });
                        mainTable.SpacingBefore = 10f;

                        // Helper to add rows
                        void AddRow(string label, string value)
                        {
                            var c1 = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(label, labelFont));
                            c1.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
                            c1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            c1.PaddingBottom = 5f;
                            c1.PaddingTop = 5f;

                            var c2 = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(value, contentFont));
                            c2.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
                            c2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            c2.PaddingBottom = 5f;
                            c2.PaddingTop = 5f;
                            c2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT;

                            mainTable.AddCell(c1);
                            mainTable.AddCell(c2);
                        }

                        int totalGuests = 1 + (companions?.Rows.Count ?? 0);

                        AddRow("Reservation ID", reservationId.ToString());
                        AddRow("Main Guest", guestName);
                        AddRow("Total Guests", $"{totalGuests} Person(s)");
                        AddRow("Room Number", roomNumber);
                        AddRow("Room Type", roomType);
                        AddRow("Check-In Date", checkIn);
                        AddRow("Check-Out Date", checkOut);
                        AddRow("Length of Stay", $"{nights} Night(s)");
                        AddRow("Total Amount", totalAmount);

                        document.Add(mainTable);

                        if (companions != null && companions.Rows.Count > 0)
                        {
                            document.Add(new iTextSharp.text.Paragraph("\n"));
                            var compHeader = new iTextSharp.text.Paragraph("ACCOMPANYING GUESTS", labelFont);
                            compHeader.SpacingAfter = 5f;
                            document.Add(compHeader);

                            var compTable = new iTextSharp.text.pdf.PdfPTable(1);
                            compTable.WidthPercentage = 100;
                            compTable.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            compTable.DefaultCell.PaddingBottom = 5f;

                            foreach (DataRow row in companions.Rows)
                            {
                                string fullName = row["FullName"]?.ToString() ?? "";

                                if (!string.IsNullOrWhiteSpace(fullName))
                                {
                                    string compText = $"• {fullName}";

                                    var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(compText, contentFont));
                                    cell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
                                    cell.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                    cell.PaddingBottom = 6f;
                                    cell.PaddingTop = 6f;
                                    compTable.AddCell(cell);
                                }
                            }
                            document.Add(compTable);
                        }

                        // FOOTER 
                        document.Add(new iTextSharp.text.Paragraph("\n\n\n"));

                        var importantNote = new iTextSharp.text.Paragraph("IMPORTANT NOTICE:", labelFont);
                        document.Add(importantNote);

                        var terms = new iTextSharp.text.Paragraph(
                            "Please present this voucher upon arrival at the front desk. " +
                            "Check-in time is 2:00 PM and Check-out time is 12:00 PM. " +
                            "For any modifications to this booking, please contact us immediately.", footerFont);
                        terms.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                        document.Add(terms);

                        //GENERATED BY 
                        var genLine = new iTextSharp.text.Paragraph($"\n\nIssued by: {createdBy} | Date: {DateTime.Now:MMMM dd, yyyy hh:mm tt}", footerFont);
                        genLine.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        document.Add(genLine);

                        document.Close();
                        writer.Close();
                    }
                });

                if (openFile)
                {
                    Process.Start(filePath);
                }

                Cursor.Current = Cursors.Default;
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Exported reservation voucher for ID: {reservationId}");
                return filePath;
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                MessageBox.Show($"An error occurred while exporting PDF: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error exporting reservation PDF: {ex.Message}");
                return null;
            }
        }
        public static async void ExportToPdfBilling(
            int reservationId,
            Cursor cursor,
            string lblGuestValue,
            string lblRoomValue,
            string lblCheckInValue,
            string lblCheckOutValue,
            string lblStatusValue,
            DataTable billingTable,
            DataTable paymentsTable,
            string lblTotalChargesValue,
            string lblTotalPaidValue,
            string lblTotalBalanceValue
            )
        {
            try
            {
                string filePath = SetPathBilling(lblGuestValue, reservationId);
                if (string.IsNullOrEmpty(filePath)) return;
                cursor = Cursors.WaitCursor;
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    iTextSharp.text.Document document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 25, 25, 30, 30);
                    iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(document, stream);

                    document.Open();

                    // fonts
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    iTextSharp.text.pdf.BaseFont baseFont = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                    var titleFont = new iTextSharp.text.Font(baseFont, 18, iTextSharp.text.Font.BOLD);
                    var headerFont = new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.BOLD);
                    var subHeaderFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD);
                    var normalFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL);
                    var smallFont = new iTextSharp.text.Font(baseFont, 8, iTextSharp.text.Font.NORMAL);

                    //title
                    var title = new iTextSharp.text.Paragraph("BILLING AND PAYMENT REPORT", titleFont)
                    {
                        Alignment = iTextSharp.text.Element.ALIGN_CENTER,
                        SpacingAfter = 5f
                    };

                    document.Add(title);

                    //generation date
                    var genDate = new iTextSharp.text.Paragraph($"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}", normalFont)
                    {
                        Alignment = iTextSharp.text.Element.ALIGN_CENTER,
                        SpacingAfter = 15f
                    };
                    document.Add(genDate);

                    // Reservation Information Section
                    document.Add(new iTextSharp.text.Paragraph("RESERVATION INFORMATION", headerFont)
                    {
                        SpacingAfter = 10f
                    });

                    var reservationTable = new iTextSharp.text.pdf.PdfPTable(2)
                    {
                        WidthPercentage = 100,
                        SpacingAfter = 15f
                    };
                    reservationTable.SetWidths(new float[] { 1f, 2f });

                    AddTableCell(reservationTable, "Reservation Number:", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(reservationTable, reservationId.ToString(), normalFont);
                    AddTableCell(reservationTable, "Guest Name:", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(reservationTable, lblGuestValue, normalFont);
                    AddTableCell(reservationTable, "Room Number:", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(reservationTable, lblRoomValue, normalFont);
                    AddTableCell(reservationTable, "Check-In Date:", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(reservationTable, lblCheckInValue, normalFont);
                    AddTableCell(reservationTable, "Check-Out Date:", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(reservationTable, lblCheckOutValue, normalFont);
                    AddTableCell(reservationTable, "Status:", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(reservationTable, lblStatusValue, normalFont);

                    document.Add(reservationTable);

                    // Billing Items Section
                    document.Add(new iTextSharp.text.Paragraph("BILLING ITEMS", headerFont) { SpacingAfter = 10f });

                    var billingItemsTable = new iTextSharp.text.pdf.PdfPTable(4)
                    {
                        WidthPercentage = 100,
                        SpacingAfter = 15f
                    };
                    billingItemsTable.SetWidths(new float[] { 2f, 3f, 1.5f, 1f });

                    // Headers
                    AddTableCell(billingItemsTable, "Date", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(billingItemsTable, "Description", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(billingItemsTable, "Amount", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(billingItemsTable, "Status", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);

                    // Data
                    if (billingTable != null && billingTable.Rows.Count > 0)
                    {
                        foreach (DataRow row in billingTable.Rows)
                        {
                            AddTableCell(billingItemsTable, Convert.ToDateTime(row["ServiceDate"]).ToString("MMM dd, yyyy hh:mm tt"), smallFont);
                            AddTableCell(billingItemsTable, row["Description"].ToString(), smallFont);
                            AddTableCell(billingItemsTable, "₱" + Convert.ToDecimal(row["Amount"]).ToString("#,##0.00"), smallFont);

                            var statusColor = row["BillingStatus"].ToString() == "Unpaid"
                                ? new iTextSharp.text.BaseColor(255, 182, 193)
                                : new iTextSharp.text.BaseColor(144, 238, 144);
                            AddTableCell(billingItemsTable, row["BillingStatus"].ToString(), smallFont, statusColor);
                        }
                    }
                    else
                    {
                        var noDataCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("No billing items found", normalFont))
                        {
                            Colspan = 4,
                            HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                            Padding = 5
                        };
                        billingItemsTable.AddCell(noDataCell);
                    }

                    document.Add(billingItemsTable);

                    // Payment History Section
                    document.Add(new iTextSharp.text.Paragraph("PAYMENT HISTORY", headerFont) { SpacingAfter = 10f });

                    var paymentTable = new iTextSharp.text.pdf.PdfPTable(4)
                    {
                        WidthPercentage = 100,
                        SpacingAfter = 15f
                    };
                    paymentTable.SetWidths(new float[] { 2f, 3f, 1.5f, 1f });

                    // Headers
                    AddTableCell(paymentTable, "Date", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(paymentTable, "Billing Item", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(paymentTable, "Amount", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);
                    AddTableCell(paymentTable, "Method", subHeaderFont, iTextSharp.text.BaseColor.LIGHT_GRAY);

                    // Data
                    if (paymentsTable != null && paymentsTable.Rows.Count > 0)
                    {
                        foreach (DataRow row in paymentsTable.Rows)
                        {
                            AddTableCell(paymentTable, Convert.ToDateTime(row["PaymentDate"]).ToString("MMM dd, yyyy hh:mm tt"), smallFont);
                            AddTableCell(paymentTable, row["BillingItem"].ToString(), smallFont);
                            AddTableCell(paymentTable, "₱" + Convert.ToDecimal(row["AmountPaid"]).ToString("#,##0.00"), smallFont);
                            AddTableCell(paymentTable, row["PaymentMethod"].ToString(), smallFont);
                        }
                    }
                    else
                    {
                        var noDataCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("No payments recorded", normalFont))
                        {
                            Colspan = 4,
                            HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                            Padding = 5
                        };
                        paymentTable.AddCell(noDataCell);
                    }

                    document.Add(paymentTable);

                    // Summary Section
                    document.Add(new iTextSharp.text.Paragraph("SUMMARY", headerFont)
                    {
                        SpacingAfter = 10f
                    });

                    var summaryTable = new iTextSharp.text.pdf.PdfPTable(2)
                    {
                        WidthPercentage = 100,
                        //HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                        SpacingAfter = 15f
                    };
                    summaryTable.SetWidths(new float[] { 1f, 1f });

                    AddTableCell(summaryTable, "Total Charges:", subHeaderFont);
                    //AddTableCell(summaryTable, lblTotalChargesValue, normalFont);
                    var lblTotalChargesValueCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(lblTotalChargesValue, normalFont))
                    {
                        Padding = 5,
                    };
                    lblTotalChargesValueCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    summaryTable.AddCell(lblTotalChargesValueCell);


                    AddTableCell(summaryTable, "Total Paid:", subHeaderFont);
                    //AddTableCell(summaryTable, lblTotalPaidValue, normalFont);
                    var lblTotalPaidValueCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(lblTotalPaidValue, normalFont))
                    {
                        Padding = 5,
                    };
                    lblTotalPaidValueCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    summaryTable.AddCell(lblTotalPaidValueCell);


                    //balance with color
                    decimal balance = decimal.Parse(lblTotalBalanceValue.Replace("₱", "").Replace(",", ""));
                    var balanceFont = new iTextSharp.text.Font(baseFont, 11, iTextSharp.text.Font.BOLD);
                    if (balance > 0)
                        balanceFont.Color = iTextSharp.text.BaseColor.RED;
                    else if (balance < 0)
                        balanceFont.Color = iTextSharp.text.BaseColor.BLUE;
                    else
                        balanceFont.Color = iTextSharp.text.BaseColor.GREEN;

                    AddTableCell(summaryTable, "Balance:", subHeaderFont);
                    //AddTableCell(summaryTable, lblTotalBalanceValue, balanceFont);
                    var lblTotalBalanceValueCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(lblTotalBalanceValue, balanceFont))
                    {
                        Padding = 5,
                    };
                    lblTotalBalanceValueCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    summaryTable.AddCell(lblTotalBalanceValueCell);

                    document.Add(summaryTable);

                    //footer
                    var footer = new iTextSharp.text.Paragraph(
                        $"\n\nReport generated by HotelMaster_Pro on {DateTime.Now:MMMM dd, yyyy hh:mm tt}\n" +
                        $"Generated by: {SessionManager.CurrentUser.fullname}",
                        smallFont
                    )
                    {
                        Alignment = iTextSharp.text.Element.ALIGN_CENTER
                    };
                    document.Add(footer);

                    document.Close();
                    writer.Close();

                    Process.Start(filePath);
                    
                    
                }
                cursor = Cursors.Default;
                MessageBox.Show("Billing report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Exported billing report to PDF for Reservation ID: {reservationId}");
            }
            catch (Exception ex)
            {
                cursor = Cursors.Default;
                MessageBox.Show($"An error occurred while exporting to PDF: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error exporting billing report to PDF: {ex.Message}");
            }
        }

        private static string SetPathCancellation(string guestName, int reservationId)
        {
            try
            {
                string folderName = ConfigurationManager.AppSettings["CancellationRecords"];
                if (string.IsNullOrEmpty(folderName)) folderName = "Cancellation_RecordsPDF";

                string projectPath = AppDomain.CurrentDomain.BaseDirectory;
                string saveDirectory = Path.Combine(projectPath, folderName);

                if (!Directory.Exists(saveDirectory)) Directory.CreateDirectory(saveDirectory);

                string cleanGuestName = string.Join("_", guestName.Split(Path.GetInvalidFileNameChars()));
                string fileName = $"CANCELLED_Res_{reservationId}_{cleanGuestName}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                return Path.Combine(saveDirectory, fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating path: {ex.Message}");
                throw;
            }
        }

        public static async void ExportCancellationToPdf(
            int reservationId,
            string guestName,
            string roomNumber,
            decimal totalPaid,
            decimal refundAmount,
            decimal cancellationFee,
            string reason,
            string processedBy)
        {
            try
            {
                string filePath = SetPathCancellation(guestName, reservationId);
                if (string.IsNullOrEmpty(filePath)) return;

                Cursor.Current = Cursors.WaitCursor;

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    var document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 30, 30, 40, 40);
                    var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(document, stream);

                    document.Open();

                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    var baseFont = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                    var titleFont = new iTextSharp.text.Font(baseFont, 20, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.RED);
                    var headerFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
                    var labelFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.GRAY);
                    var contentFont = new iTextSharp.text.Font(baseFont, 11, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

                    var refundFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(34, 139, 34));
                    var feeFont = new iTextSharp.text.Font(baseFont, 11, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.RED);

                    // TITLE
                    var title = new iTextSharp.text.Paragraph("CANCELLATION RECEIPT", titleFont);
                    title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    title.SpacingAfter = 10f;
                    document.Add(title);

                    var subTitle = new iTextSharp.text.Paragraph($"Ref No: {reservationId} | Date: {DateTime.Now:MMM dd, yyyy}", labelFont);
                    subTitle.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    subTitle.SpacingAfter = 20f;
                    document.Add(subTitle);

                    //GUEST DETAILS TABLE
                    var detailsTable = new iTextSharp.text.pdf.PdfPTable(2);
                    detailsTable.WidthPercentage = 100;
                    detailsTable.SetWidths(new float[] { 1f, 2f });
                    detailsTable.SpacingAfter = 20f;

                    void AddRow(string lbl, string val)
                    {
                        var c1 = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(lbl, labelFont)) { Border = 0, PaddingBottom = 5 };
                        var c2 = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(val, contentFont)) { Border = 0, PaddingBottom = 5 };
                        detailsTable.AddCell(c1);
                        detailsTable.AddCell(c2);
                    }

                    AddRow("Guest Name:", guestName);
                    AddRow("Room Number:", roomNumber);
                    AddRow("Reason for Cancellation:", reason);

                    document.Add(detailsTable);

                    //SEPARATOR
                    iTextSharp.text.pdf.draw.LineSeparator line = new iTextSharp.text.pdf.draw.LineSeparator(1f, 100f, iTextSharp.text.BaseColor.LIGHT_GRAY, iTextSharp.text.Element.ALIGN_CENTER, -1);
                    document.Add(new iTextSharp.text.Chunk(line));
                    document.Add(new iTextSharp.text.Paragraph("\n"));

                    //REFUND CALCULATION TABLE
                    var financeTable = new iTextSharp.text.pdf.PdfPTable(2);
                    financeTable.WidthPercentage = 80;
                    financeTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                    financeTable.SetWidths(new float[] { 3f, 2f });
                    financeTable.SpacingBefore = 10f;

                    // Header
                    var h1 = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("Description", headerFont)) { BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY, Padding = 8 };
                    var h2 = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("Amount", headerFont)) { BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY, Padding = 8, HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT };
                    financeTable.AddCell(h1);
                    financeTable.AddCell(h2);

                    //Total Paid
                    financeTable.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("Total Amount Paid by Guest", contentFont)) { Padding = 6 });
                    financeTable.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("₱ " + totalPaid.ToString("N2"), contentFont)) { Padding = 6, HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT });

                    //Cancellation Fee (Red)
                    financeTable.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("Less: Cancellation Fee (25%)", contentFont)) { Padding = 6 });
                    financeTable.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("- ₱ " + cancellationFee.ToString("N2"), feeFont)) { Padding = 6, HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT });

                    //Net Refund (Green)
                    var totalLabel = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("TOTAL REFUND DUE", headerFont)) { Padding = 10, BorderWidthTop = 2 };
                    var totalVal = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("₱ " + refundAmount.ToString("N2"), refundFont)) { Padding = 10, BorderWidthTop = 2, HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT };

                    financeTable.AddCell(totalLabel);
                    financeTable.AddCell(totalVal);

                    document.Add(financeTable);

                    //DISCLAIMER
                    document.Add(new iTextSharp.text.Paragraph("\n\n"));
                    var disclaimer = new iTextSharp.text.Paragraph(
                        "POLICY ACKNOWLEDGMENT: \n" +
                        "This document serves as proof of cancellation. The refund amount shown above (75% of total paid) " +
                        "has been processed according to company policy. Please allow 3-5 banking days for the reversal.",
                        new iTextSharp.text.Font(baseFont, 9, iTextSharp.text.Font.ITALIC, iTextSharp.text.BaseColor.GRAY));
                    disclaimer.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                    document.Add(disclaimer);

                    //FOOTER
                    document.Add(new iTextSharp.text.Paragraph("\n\n\n"));
                    var processedLine = new iTextSharp.text.Paragraph($"Processed by: {processedBy}", contentFont);
                    document.Add(processedLine);

                    document.Close();
                    writer.Close();

                    Process.Start(filePath);
                }

                Cursor.Current = Cursors.Default;
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Exported Cancellation PDF for ID: {reservationId}");
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                MessageBox.Show($"Error exporting PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AddTableCell(
            iTextSharp.text.pdf.PdfPTable table,
            string text,
            iTextSharp.text.Font font, 
            iTextSharp.text.BaseColor backgroundColor = null)
        {
            var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(text, font))
            {
                Padding = 5,
                BackgroundColor = backgroundColor
            };

            table.AddCell(cell);
        }
        public static void ColorizeRows(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["DaysOverdue"].Value != null)
                {
                    int daysOverdue = Convert.ToInt32(row.Cells["DaysOverdue"].Value);

                    if (daysOverdue >= 7)
                    {
                        // Critical - Dark Red
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 200, 200);
                        row.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 150, 150);
                    }
                    else if (daysOverdue >= 3)
                    {
                        // Warning - Orange
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 230, 200);
                        row.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 200, 150);
                    }
                    else
                    {
                        // Recent - Light Yellow
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 205);
                        row.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 235, 180);
                    }
                }
            }
        }

        public static async Task SendPaymentConfirmationEmail(
            string emailAddress,
            int reservationId, 
            string guestName, 
            DateTime checkInDate,
            DateTime checkOutDate,
            string roomTypeName,
            decimal totalAmount,
            Cursor cursor,
            int numberOfGuests,
            string attachmentPath = null
            )
        {
            cursor = Cursors.WaitCursor;
            if (! await CheckInternetConnection()) return; 

            try
            {
                var emailBody = GetReservationTemplate();

                emailBody = emailBody.Replace("[Reservation_ID]", $"{reservationId}");
                emailBody = emailBody.Replace("[Guest_Name]", $"{guestName}");

                emailBody = emailBody.Replace("[Check_in_Date]", $"{checkInDate}");
                emailBody = emailBody.Replace("[Check_out_Date]", $"{$"{checkOutDate}"}");
                emailBody = emailBody.Replace("[Room_Type_Name]", $"{roomTypeName}");
                emailBody = emailBody.Replace("[Number_of_Guests]", $"{numberOfGuests}");
                string totalAmountFormatted = totalAmount.ToString("N2");
                emailBody = emailBody.Replace("[Total_Amount]", $"₱ {totalAmountFormatted}");

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("HotelMaster Pro", EncryptionHelper.DecryptText(Properties.Settings.Default.SYSTEM_EMAIL)));
                message.To.Add(new MailboxAddress("", emailAddress));
                message.Subject = "Reservation Confirmation";

                var builder = new BodyBuilder();
                builder.HtmlBody = emailBody.ToString();

                if (!string.IsNullOrEmpty(attachmentPath) && File.Exists(attachmentPath))
                {
                    builder.Attachments.Add(attachmentPath);
                }

                message.Body = builder.ToMessageBody();

                //SEND
                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(EncryptionHelper.DecryptText(Properties.Settings.Default.SYSTEM_EMAIL),EncryptionHelper.DecryptText(Properties.Settings.Default.SYSTEM_PASSWORD));
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                MessageBox.Show("Email Sent Successfully!");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                cursor = Cursors.Default;
            }
        }

        public static async Task SendCancellationEmail(
            string emailAddress,
            int reservationId,
            string guestName,
            string roomNumber,
            decimal totalPaid,
            Cursor cursor
            )
        {
            cursor = Cursors.WaitCursor;
            if (!await CheckInternetConnection()) return;

            try
            {
                decimal refundPercentage = 0.75m;
                decimal refundAmount = totalPaid * refundPercentage;
                decimal cancellationFee = totalPaid - refundAmount;

                var emailBody = GetCancellationTemplate();

                emailBody = emailBody.Replace("[Reservation_ID]", $"{reservationId}");
                emailBody = emailBody.Replace("[Guest_Name]", $"{guestName}");
                emailBody = emailBody.Replace("[Room_Number]", $"{roomNumber}");

                emailBody = emailBody.Replace("[Total_Paid]", $"₱ {totalPaid:N2}");
                emailBody = emailBody.Replace("[Refund_Amount]", $"₱ {refundAmount:N2}");
                emailBody = emailBody.Replace("[Cancellation_Fee]", $"₱ {cancellationFee:N2}");
                emailBody = emailBody.Replace("[Date_Cancelled]", DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"));

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("HotelMaster Pro", EncryptionHelper.DecryptText(Properties.Settings.Default.SYSTEM_EMAIL)));
                message.To.Add(new MailboxAddress("", emailAddress));
                message.Subject = $"Cancellation Processed - Reservation Number: {reservationId}";

                var builder = new BodyBuilder();
                builder.HtmlBody = emailBody.ToString();
                message.Body = builder.ToMessageBody();

                //Send
                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(EncryptionHelper.DecryptText(Properties.Settings.Default.SYSTEM_EMAIL), EncryptionHelper.DecryptText(Properties.Settings.Default.SYSTEM_PASSWORD));
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                MessageBox.Show("Cancellation notification sent to guest.", "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending cancellation email: {ex.Message}");
            }
            finally
            {
                cursor = Cursors.Default;
            }
        }
        public static async Task<bool> CheckInternetConnection()
        {
            try
            {
                using (var ping = new Ping())
                {
                    var reply = ping.Send("8.8.8.8", 2000);

                    return reply != null && reply.Status == IPStatus.Success;
                }
            }
            catch (PingException)
            {
                MessageBox.Show("No internet connection detected. Email will not send.");
                await Logs.LogErrorAsync("No internet connection detected. Email will not send.");
                return false;
            }
        }
        private static StringBuilder GetReservationTemplate()
        {
            var builder = new StringBuilder();
            return builder.Append(@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>Reservation Confirmation</title>
    <style>
        body { 
            margin: 0; 
            padding: 0; 
            background-color: #f4f4f4; 
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
            text-align: center;
        }
        .brand-header { 
            font-size: 24px; 
            font-weight: bold; 
            color: #ffffff; 
            text-decoration: none; 
        }
    </style>
</head>

<body>

    <table width=""600"" align=""center"" cellpadding=""0"" cellspacing=""0"" 
           style=""margin: 20px auto; background-color: #ffffff;
                  border: 1px solid #dddddd; border-radius: 8px; overflow: hidden; text-align:center;"">

        <tr>
            <td style=""padding: 30px 20px; background-color: #0B5394;"" align=""center"">
                <span class=""brand-header"">HotelMaster_Pro</span>
            </td>
        </tr>

        <tr>
            <td align=""center"" style=""padding: 20px; background-color: #6FA8DC; color: #ffffff;"">
                <h1 style=""margin: 0; font-size: 24px; font-weight: normal;"">Reservation Confirmed</h1>
                <p style=""margin: 5px 0 0 0; font-size: 14px; color: #ecf0f1;"">Reservation Number: <strong>[Reservation_ID]</strong></p>
            </td>
        </tr>

        <tr>
            <td style=""padding: 30px;"" align=""center"">

                <p style=""font-size: 16px; color: #333333; margin-bottom: 20px; text-align:left;"">
                    Dear <strong>[Guest_Name]</strong>,
                </p>

                <p style=""font-size: 15px; color: #555555; line-height: 1.6; text-align:center; max-width: 500px; margin:auto;"">
                    Thank you for choosing us! We are thrilled to confirm your booking. 
                    Your room has been reserved and our team is preparing for your arrival.
                </p>

                <!-- Keep details table left-aligned internally for readability -->
                <table width=""100%"" cellpadding=""0"" cellspacing=""0"" 
                       style=""background-color: #f9f9f9; border: 1px solid #eeeeee;
                              border-radius: 4px; margin-top: 20px; text-align:left;"">

                    <tr>
                        <td style=""padding: 15px; border-bottom: 1px solid #eeeeee;"">
                            <strong>Check-In:</strong><br>
                            <span style=""color: #2c3e50;"">[Check_in_Date]</span>
                        </td>
                        <td style=""padding: 15px; border-bottom: 1px solid #eeeeee;"">
                            <strong>Check-Out:</strong><br>
                            <span style=""color: #2c3e50;"">[Check_out_Date]</span>
                        </td>
                    </tr>

                    <tr>
                        <td style=""padding: 15px; border-bottom: 1px solid #eeeeee;"">
                            <strong>Room Type:</strong><br>
                            <span style=""color: #2c3e50;"">[Room_Type_Name]</span>
                        </td>
                        <td style=""padding: 15px; border-bottom: 1px solid #eeeeee;"">
                            <strong>Guests:</strong><br>
                            <span style=""color: #2c3e50;"">[Number_of_Guests]</span>
                        </td>
                    </tr>

                    <tr>
                        <td colspan=""2"" style=""padding: 15px; background-color: #ecf0f1; border-radius: 0 0 4px 4px;"">
                            <strong style=""color: #2c3e50;"">Total:</strong>
                            <span style=""color: #e74c3c; font-size: 16px;"">[Total_Amount]</span>
                        </td>
                    </tr>
                </table>

                <p style=""margin-top: 25px; font-size: 14px; color: #777777;"">
                    *Please present a valid government ID upon check-in.
                </p>
            </td>
        </tr>

        <tr>
            <td align=""center"" style=""padding: 20px; background-color: #eeeeee; color: #777777; font-size: 12px;"">
                <p style=""margin: 0;"">&copy; 2025 HotelMaster_Pro Reservation System</p>
                <p style=""margin: 5px 0;"">Balayan Batangas, Philippines | hotelmasterpro.main@gmail.com | +(63)9123456789</p>
            </td>
        </tr>

    </table>

</body>
</html>
");
        }
        private static StringBuilder GetCancellationTemplate()
        {
            var builder = new StringBuilder();
            return builder.Append(@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>Reservation Cancellation</title>
    <style>
        body { margin: 0; padding: 0; background-color: #f4f4f4; font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; }
        /* Responsive adjustments usually go here, but inline styles are used for email compatibility */
    </style>
</head>
<body>
    <table width=""600"" align=""center"" cellpadding=""0"" cellspacing=""0"" 
           style=""margin: 20px auto; background-color: #ffffff; border: 1px solid #dddddd; border-radius: 8px; overflow: hidden; box-shadow: 0 2px 5px rgba(0,0,0,0.1);"">
        
        <tr>
            <td style=""padding: 30px 20px; background-color: #0B5394; text-align: center;"">
                <span style=""font-size: 26px; font-weight: bold; color: #ffffff; letter-spacing: 1px;"">HotelMaster_Pro</span>
            </td>
        </tr>
        
        <tr>
            <td align=""center"" style=""padding: 15px; background-color: #6FA8DC; color: #ffffff;"">
                <h1 style=""margin: 0; font-size: 20px; font-weight: normal; text-transform: uppercase; letter-spacing: 0.5px;"">Cancellation Confirmed</h1>
                <p style=""margin: 5px 0 0 0; font-size: 13px; opacity: 0.9;"">Reservation Number: <strong>[Reservation_ID]</strong></p>
            </td>
        </tr>

        <tr>
            <td style=""padding: 40px 30px;"">
                <p style=""font-size: 16px; color: #333333; margin-top: 0;"">Dear <strong>[Guest_Name]</strong>,</p>
                
                <p style=""font-size: 15px; color: #555555; line-height: 1.6;"">
                    We are writing to confirm that your reservation for Room <strong>[Room_Number]</strong> has been successfully cancelled as of <strong>[Date_Cancelled]</strong>.
                </p>

                <p style=""font-size: 15px; color: #555555; line-height: 1.6;"">
                    In accordance with our cancellation policy, a fee of 25% has been applied. The remaining <strong>75% of the total amount paid</strong> has been initiated for refund.
                </p>

                <table width=""100%"" cellpadding=""12"" cellspacing=""0"" 
                       style=""background-color: #f8f9fa; border: 1px solid #e0e0e0; border-radius: 6px; margin-top: 25px; margin-bottom: 25px;"">
                    <tr>
                        <td style=""border-bottom: 1px solid #e0e0e0; color: #555;"">Total Amount Paid:</td>
                        <td style=""border-bottom: 1px solid #e0e0e0; text-align: right; color: #333;""><strong>[Total_Paid]</strong></td>
                    </tr>
                    <tr>
                        <td style=""border-bottom: 1px solid #e0e0e0; color: #555;"">Less: Cancellation Fee (25%):</td>
                        <td style=""border-bottom: 1px solid #e0e0e0; text-align: right; color: #7f8c8d;"">-[Cancellation_Fee]</td>
                    </tr>
                    <tr>
                        <td style=""background-color: #ecf0f1; border-bottom-left-radius: 6px; color: #0B5394; font-weight: bold;"">Total Refund Amount:</td>
                        <td style=""background-color: #ecf0f1; border-bottom-right-radius: 6px; text-align: right; font-size: 18px; color: #27ae60; font-weight: bold;"">[Refund_Amount]</td>
                    </tr>
                </table>

                <p style=""font-size: 13px; color: #777777; line-height: 1.5;"">
                    The refund has been processed to your original method of payment. Please allow <strong>3-5 business days</strong> for the funds to appear in your account, depending on your bank's processing times.
                </p>
                
                <p style=""font-size: 15px; color: #333333; margin-top: 30px;"" align=""center"";>
                    We hope to have the opportunity to welcome you in the future.
                </p>
            </td>
        </tr>
        
        <tr>
            <td align=""center"" style=""padding: 20px; background-color: #f4f4f4; border-top: 1px solid #dddddd; color: #888888; font-size: 12px;"">
                <p style=""margin: 0;"">&copy; 2025 HotelMaster_Pro System. All rights reserved.</p>
                <p style=""margin: 5px 0 0 0;"">Need help? Contact us at hotelmasterpro.main@gmail.com</p>
            </td>
        </tr>
    </table>
</body>
</html>
");
        }
    }
}
