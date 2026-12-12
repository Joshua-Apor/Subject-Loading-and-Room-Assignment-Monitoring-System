using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmReports : UserControl
    {
        private readonly ReportContext _context = new ReportContext();
        private string _activeTermLabel = "Current Term";
        private int _printRowIndex = 0;

        public frmReports()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            cmbReport.SelectedIndexChanged += (s, e) => LoadSelectedReport();
            VisibleChanged += (s, e) => { if (Visible) LoadSelectedReport(); };

            cmbReport.SelectedIndex = 0;
        }

        private void LoadSelectedReport()
        {
            ReportContext.ReportResult data = _context.LoadReport(cmbReport.SelectedIndex);

            if (data.Error != null)
            {
                dgvReports.Rows.Clear();
                MessageBox.Show("Failed to generate report:\n" + data.Error, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _activeTermLabel = data.SemesterLabel;

            colRep1.HeaderText = data.Headers[0];
            colRep2.HeaderText = data.Headers[1];
            colRep3.HeaderText = data.Headers[2];
            colRep4.HeaderText = data.Headers[3];
            colRep5.HeaderText = data.Headers[4];

            dgvReports.Rows.Clear();
            foreach (var row in data.Rows)
                dgvReports.Rows.Add(row.Col1, row.Col2, row.Col3, row.Col4, row.Col5);

            dgvReports.ClearSelection();
        }

        private bool HasExportableRecords() => dgvReports.Rows.Count > 0;

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (!HasExportableRecords())
            {
                MessageBox.Show("No record available to export.", "No Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog
            {
                Filter = "Excel CSV File (*.csv)|*.csv",
                FileName = $"{SanitizeFileName(cmbReport.Text)}_{DateTime.Now:yyyyMMdd}.csv",
                Title = "Export Report to Excel"
            })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"\"{cmbReport.Text} ({_activeTermLabel})\"");
                    sb.AppendLine($"\"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}\"");
                    sb.AppendLine();

                    sb.AppendLine(string.Join(",", dgvReports.Columns.Cast<DataGridViewColumn>().Select(c => CsvEscape(c.HeaderText))));

                    foreach (DataGridViewRow row in dgvReports.Rows)
                    {
                        if (row.IsNewRow) continue;
                        sb.AppendLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => CsvEscape(c.Value?.ToString() ?? ""))));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Excel report exported successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export was not successful:\n" + ex.Message, "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (!HasExportableRecords())
            {
                MessageBox.Show("No record available to export.", "No Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog
            {
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = $"{SanitizeFileName(cmbReport.Text)}_{DateTime.Now:yyyyMMdd}.pdf",
                Title = "Export Report to PDF"
            })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _printRowIndex = 0;
                    using (var doc = new PrintDocument())
                    {
                        doc.PrintController = new StandardPrintController();
                        doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                        doc.PrinterSettings.PrintToFile = true;
                        doc.PrinterSettings.PrintFileName = sfd.FileName;
                        doc.DefaultPageSettings.Landscape = true;
                        doc.PrintPage += PrintReportPage;
                        doc.Print();
                    }

                    MessageBox.Show("PDF report exported successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export was not successful:\n" + ex.Message, "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PrintReportPage(object sender, PrintPageEventArgs e)
        {
            int left = e.MarginBounds.Left, top = e.MarginBounds.Top, width = e.MarginBounds.Width, y = top;

            using (var titleFont = new Font("Segoe UI", 14F, FontStyle.Bold))
            using (var subFont = new Font("Segoe UI", 9F))
            using (var headerFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var cellFont = new Font("Segoe UI", 8.5F))
            using (var headerBrush = new SolidBrush(Color.FromArgb(16, 61, 44)))
            {
                e.Graphics.DrawString($"{cmbReport.Text} — {_activeTermLabel}", titleFont, Brushes.Black, left, y);
                y += 26;
                e.Graphics.DrawString($"Generated on {DateTime.Now:MMMM dd, yyyy hh:mm tt}", subFont, Brushes.DimGray, left, y);
                y += 26;

                int colCount = dgvReports.Columns.Count;
                int colWidth = width / colCount;
                int rowHeight = 28;

                e.Graphics.FillRectangle(headerBrush, left, y, width, rowHeight);
                for (int c = 0; c < colCount; c++)
                    e.Graphics.DrawString(dgvReports.Columns[c].HeaderText, headerFont, Brushes.White, new RectangleF(left + (c * colWidth) + 6, y + 6, colWidth - 12, rowHeight - 8));
                y += rowHeight;

                while (_printRowIndex < dgvReports.Rows.Count)
                {
                    if (y + rowHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    var row = dgvReports.Rows[_printRowIndex];
                    if (_printRowIndex % 2 == 1)
                    {
                        using (var altBrush = new SolidBrush(Color.FromArgb(245, 249, 247)))
                            e.Graphics.FillRectangle(altBrush, left, y, width, rowHeight);
                    }

                    for (int c = 0; c < colCount; c++)
                        e.Graphics.DrawString(row.Cells[c].Value?.ToString() ?? "", cellFont, Brushes.Black, new RectangleF(left + (c * colWidth) + 6, y + 6, colWidth - 12, rowHeight - 8));

                    e.Graphics.DrawLine(Pens.LightGray, left, y + rowHeight, left + width, y + rowHeight);
                    y += rowHeight;
                    _printRowIndex++;
                }

                e.HasMorePages = false;
            }
        }

        private static string CsvEscape(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
        private static string SanitizeFileName(string name) => string.Concat(name.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
    }
}