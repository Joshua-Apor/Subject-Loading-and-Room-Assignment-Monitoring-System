using System.Drawing;

using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public static class Theme
    {
        public static readonly Color PrimaryDark = Color.FromArgb(16, 61, 44);      // #103D2C
        public static readonly Color Primary = Color.FromArgb(22, 101, 69);         // #166545
        public static readonly Color PrimaryHover = Color.FromArgb(30, 126, 87);    // #1E7E57
        public static readonly Color Accent = Color.FromArgb(16, 185, 129);         // #10B981
        public static readonly Color AccentSoft = Color.FromArgb(209, 250, 229);    // #D1FAE5
        public static readonly Color Background = Color.FromArgb(244, 247, 245);    // #F4F7F5
        public static readonly Color Surface = Color.White;
        public static readonly Color Border = Color.FromArgb(222, 231, 226);
        public static readonly Color TextPrimary = Color.FromArgb(20, 38, 30);
        public static readonly Color TextSecondary = Color.FromArgb(95, 118, 107);
        public static readonly Color RowAlt = Color.FromArgb(249, 252, 250);
        public static readonly Color WarningBg = Color.FromArgb(254, 243, 199);
        public static readonly Color WarningText = Color.FromArgb(180, 83, 9);

        public static readonly Color GridSelectionBack = Color.FromArgb(220, 240, 225); // #DCF0E1
        public static readonly Color GridSelectionFore = Color.FromArgb(35, 75, 55);    // #234B37

        public static void ApplyGridSelection(Control root)
        {
            if (root == null) return;

            var grid = root as DataGridView;
            if (grid != null)
                ApplyGridSelection(grid);

            foreach (Control child in root.Controls)
                ApplyGridSelection(child);
        }

        private static void ApplyGridSelection(DataGridView grid)
        {
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ApplySelection(grid.DefaultCellStyle);
            ApplySelection(grid.AlternatingRowsDefaultCellStyle);
            ApplySelection(grid.RowsDefaultCellStyle);
            ApplySelection(grid.RowTemplate.DefaultCellStyle);

            DataGridViewCellStyle headerStyle = grid.ColumnHeadersDefaultCellStyle;
            headerStyle.SelectionBackColor = headerStyle.BackColor.IsEmpty ? Theme.PrimaryDark : headerStyle.BackColor;
            headerStyle.SelectionForeColor = headerStyle.ForeColor.IsEmpty ? Color.White : headerStyle.ForeColor;

            foreach (DataGridViewColumn column in grid.Columns)
                ApplySelection(column.DefaultCellStyle);

            foreach (DataGridViewRow row in grid.Rows)
            {
                ApplySelection(row.DefaultCellStyle);
                foreach (DataGridViewCell cell in row.Cells)
                    ApplySelection(cell.Style);
            }
        }

        private static void ApplySelection(DataGridViewCellStyle style)
        {
            style.SelectionBackColor = GridSelectionBack;
            style.SelectionForeColor = GridSelectionFore;
        }
    }
}
