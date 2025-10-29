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

            foreach (DataGridViewColumn column in dataGridView.Columns)
                if (column.Visible) column.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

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
                lastVisibleColumn.FillWeight = 1;
                lastVisibleColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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
    }
}
