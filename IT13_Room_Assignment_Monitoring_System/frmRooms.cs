using System;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmRooms : UserControl
    {
        public frmRooms()
        {
            InitializeComponent();

            dgvInventory.Rows.Add("Lab 301", "IT Building - 3F", "Computer Laboratory", "40", "Occupied (IT 13)");
            dgvInventory.Rows.Add("Lab 302", "IT Building - 3F", "Database / Software Lab", "40", "Occupied (IT 15)");
            dgvInventory.Rows.Add("Room 105", "Main Building - 1F", "Lecture Room", "50", "Available");
            dgvInventory.Rows.Add("Room 204", "Academic Hall - 2F", "Lecture Room", "45", "Occupied (CS 21)");
            dgvInventory.Rows.Add("Lab 304", "IT Building - 3F", "Networking Lab", "35", "Available");

            dgvAvailability.Rows.Add("Lab 301", "IT 13 (BSIT-2A)", "IT 18 (BSIT-3B)", "Available", "IT 22 (BSIT-3A)");
            dgvAvailability.Rows.Add("Lab 302", "IT 15 (BSIT-3A)", "Available", "CS 21 Lab (BSCS-2B)", "Available");
            dgvAvailability.Rows.Add("Room 105", "Available", "GE 04 (BSIT-1C)", "GE 02 (BSCS-1A)", "Available");
            dgvAvailability.Rows.Add("Room 204", "CS 21 (BSCS-2B)", "Available", "CS 32 (BSCS-3A)", "Available");
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            using (var dlg = new SampleEntryDialog("Add New Room", new[]
            {
                ("Room Number", "Room 208", (string[])null),
                ("Building / Floor", "Academic Hall - 2F", null),
                ("Room Type", "Lecture Room", new[] { "Lecture Room", "Computer Laboratory", "Networking Lab", "Auditorium" }),
                ("Capacity", "45", null)
            }))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                    dgvInventory.Rows.Add(dlg.Values["Room Number"], dlg.Values["Building / Floor"], dlg.Values["Room Type"], dlg.Values["Capacity"], "Available");
            }
        }

        private void dgvAvailability_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex > 0 && e.Value != null)
            {
                if (e.Value.ToString() == "Available")
                {
                    e.CellStyle.BackColor = Theme.AccentSoft;
                    e.CellStyle.ForeColor = Theme.PrimaryDark;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.BackColor = Theme.WarningBg;
                    e.CellStyle.ForeColor = Theme.WarningText;
                }
            }
        }
    }
}
