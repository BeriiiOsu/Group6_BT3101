using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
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
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        break;
                    case "Occupied":
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
                        break;
                    case "Maintenance":
                        row.DefaultCellStyle.BackColor = Color.LightSalmon;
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
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                        break;
                    case "Confirmed":
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        break;
                    case "CheckedIn":
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
                        break;
                    case "Cancelled":
                        row.DefaultCellStyle.BackColor = Color.Pink;
                        break;
                    case "CheckedOut":
                        row.DefaultCellStyle.BackColor = Color.LightGray;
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
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        break;
                    case "False":
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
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
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        break;
                    case "CheckedIn":
                    case "Checked-In":
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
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
                if (checkInDate == today) row.DefaultCellStyle.BackColor = Color.LightGreen; 
                else if (checkInDate > today) row.DefaultCellStyle.BackColor = Color.White;
                else row.DefaultCellStyle.BackColor = Color.LightSalmon;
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
                    row.DefaultCellStyle.BackColor = Color.LightSalmon; // Overdue
                }
                else if (checkOutDate == DateTime.Today)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow; // Today
                }

                if (balance > 0)
                {
                    row.Cells["Balance"].Style.ForeColor = Color.Red;
                    row.Cells["Balance"].Style.Font = new Font(dgvCheckOutList.Font, FontStyle.Bold);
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
                    row.DefaultCellStyle.BackColor = Color.LightPink;
                }
                else if (status == "Paid")
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
            }
        }
    }
}
