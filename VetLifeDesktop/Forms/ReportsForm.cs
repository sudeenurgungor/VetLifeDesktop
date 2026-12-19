using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VetLifeDesktop.DataAccess;

namespace VetLifeDesktop.Forms
{
    public class ReportsForm : Form
    {
        private readonly ReportRepository _reportRepo = new ReportRepository();

        private readonly DateTimePicker _dtpStart = new DateTimePicker();
        private readonly DateTimePicker _dtpEnd = new DateTimePicker();
        private readonly Label _lblSummary = new Label();
        private readonly DataGridView _dgvReport = new DataGridView();
        private readonly Panel _pnlChart = new Panel();
        private readonly RadioButton _rbFinancial = new RadioButton { Text = "Revenue & Treatments", Checked = true, AutoSize = true };
        private readonly RadioButton _rbVaccines = new RadioButton { Text = "Upcoming Vaccines", AutoSize = true };

        private Dictionary<string, decimal> _chartData = new Dictionary<string, decimal>();

        public ReportsForm()
        {
            BuildUI();
            LoadReportData();
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);

            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var flowTop = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            _dtpStart.Format = DateTimePickerFormat.Short;
            _dtpStart.Width = 110;
            _dtpStart.Value = DateTime.Now.AddMonths(-1);

            _dtpEnd.Format = DateTimePickerFormat.Short;
            _dtpEnd.Width = 110;
            _dtpEnd.Value = DateTime.Now;

            var btnFilter = CreateBtn("Generate", Color.FromArgb(37, 99, 235), 95, (s, e) => LoadReportData());
            var btnExcel = CreateBtn("📊 Export Excel", Color.FromArgb(5, 150, 105), 120, (s, e) => ExportToExcelCsv());
            var btnPdf = CreateBtn("📄 Print / PDF", Color.FromArgb(124, 58, 237), 120, (s, e) => ExportToPdfPrint());

            _rbFinancial.CheckedChanged += (s, e) => { if (_rbFinancial.Checked) LoadReportData(); };
            _rbVaccines.CheckedChanged += (s, e) => { if (_rbVaccines.Checked) LoadVaccineData(); };

            flowTop.Controls.Add(new Label { Text = "From:", AutoSize = true, Padding = new Padding(0, 7, 3, 0) });
            flowTop.Controls.Add(_dtpStart);
            flowTop.Controls.Add(new Label { Text = "To:", AutoSize = true, Padding = new Padding(8, 7, 3, 0) });
            flowTop.Controls.Add(_dtpEnd);
            flowTop.Controls.Add(btnFilter);
            flowTop.Controls.Add(_rbFinancial);
            flowTop.Controls.Add(_rbVaccines);
            flowTop.Controls.Add(btnExcel);
            flowTop.Controls.Add(btnPdf);

            pnlTop.Controls.Add(flowTop);

            _lblSummary.Dock = DockStyle.Top;
            _lblSummary.Height = 38;
            _lblSummary.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            _lblSummary.ForeColor = Color.FromArgb(30, 41, 59);
            _lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            _lblSummary.Padding = new Padding(5, 5, 0, 0);

            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            var grpTable = new GroupBox
            {
                Text = "Detailed Report Table",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            _dgvReport.Dock = DockStyle.Fill;
            _dgvReport.ReadOnly = true;
            _dgvReport.AllowUserToAddRows = false;
            _dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvReport.BackgroundColor = Color.White;
            _dgvReport.RowHeadersVisible = false;
            _dgvReport.Font = new Font("Segoe UI", 9);
            grpTable.Controls.Add(_dgvReport);

            var grpChart = new GroupBox
            {
                Text = "Revenue by Species (Chart)",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            _pnlChart.Dock = DockStyle.Fill;
            _pnlChart.BackColor = Color.White;
            _pnlChart.Paint += PnlChart_Paint;
            _pnlChart.Resize += (s, e) => _pnlChart.Invalidate();
            grpChart.Controls.Add(_pnlChart);

            split.Controls.Add(grpTable, 0, 0);
            split.Controls.Add(grpChart, 1, 0);

            this.Controls.Add(split);
            this.Controls.Add(_lblSummary);
            this.Controls.Add(pnlTop);
        }

        private Button CreateBtn(string text, Color color, int width, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Width = width,
                Height = 30,
                Margin = new Padding(6, 2, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private void LoadReportData()
        {
            try
            {
                DataTable dt = _reportRepo.GetFinancialReport(_dtpStart.Value.Date, _dtpEnd.Value.Date);
                _dgvReport.DataSource = dt;

                decimal totalRevenue = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totalRevenue += Convert.ToDecimal(row["Amount ($)"]);
                }

                _lblSummary.Text = $"Period Summary: {dt.Rows.Count} Procedures  |  Total Revenue: ${totalRevenue:N2}";

                _chartData = _reportRepo.GetRevenueBySpecies(_dtpStart.Value.Date, _dtpEnd.Value.Date);
                _pnlChart.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Report error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadVaccineData()
        {
            try
            {
                DataTable dt = _reportRepo.GetUpcomingVaccines();
                _dgvReport.DataSource = dt;
                _lblSummary.Text = $"Total Upcoming Vaccination Reminders: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading vaccines: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PnlChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (_chartData == null || _chartData.Count == 0)
            {
                using var font = new Font("Segoe UI", 10, FontStyle.Italic);
                g.DrawString("No revenue data for the selected date range.", font, Brushes.Gray, 20, 40);
                return;
            }

            int margin = 40;
            int chartWidth = _pnlChart.Width - (margin * 2);
            int chartHeight = _pnlChart.Height - (margin * 2);
            if (chartWidth <= 20 || chartHeight <= 20) return;

            decimal maxVal = _chartData.Values.Max();
            if (maxVal <= 0) maxVal = 1;

            using var axisPen = new Pen(Color.LightGray, 2);
            g.DrawLine(axisPen, margin, margin, margin, margin + chartHeight);
            g.DrawLine(axisPen, margin, margin + chartHeight, margin + chartWidth, margin + chartHeight);

            Color[] palette =
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(5, 150, 105),
                Color.FromArgb(217, 119, 6),
                Color.FromArgb(124, 58, 237),
                Color.FromArgb(220, 38, 38)
            };

            int count = _chartData.Count;
            int slotWidth = chartWidth / count;
            int barWidth = Math.Min(65, slotWidth - 20);
            int index = 0;

            using var labelFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var valueFont = new Font("Segoe UI", 8f, FontStyle.Regular);

            foreach (var item in _chartData)
            {
                int barHeight = (int)((item.Value / maxVal) * (chartHeight - 25));
                int x = margin + (index * slotWidth) + (slotWidth - barWidth) / 2;
                int y = margin + chartHeight - barHeight;

                using var brush = new SolidBrush(palette[index % palette.Length]);
                g.FillRectangle(brush, x, y, barWidth, barHeight);

                string valText = $"${item.Value:N0}";
                g.DrawString(valText, valueFont, Brushes.Black, x, y - 18);
                g.DrawString(item.Key, labelFont, Brushes.DimGray, x, margin + chartHeight + 6);

                index++;
            }
        }

        private void ExportToExcelCsv()
        {
            if (_dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel CSV File (*.csv)|*.csv",
                FileName = $"VetLife_Report_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var sb = new StringBuilder();
                    var headers = new List<string>();
                    foreach (DataGridViewColumn col in _dgvReport.Columns)
                        headers.Add(col.HeaderText);
                    sb.AppendLine(string.Join(",", headers));

                    foreach (DataGridViewRow row in _dgvReport.Rows)
                    {
                        var cells = new List<string>();
                        foreach (DataGridViewCell cell in row.Cells)
                            cells.Add($"\"{cell.Value?.ToString()?.Replace("\"", "'") ?? ""}\"");
                        sb.AppendLine(string.Join(",", cells));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Report exported to Excel CSV successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Export error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportToPdfPrint()
        {
            if (_dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data available to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var printDoc = new PrintDocument();
            printDoc.DocumentName = "VetLife Clinic Report";
            printDoc.PrintPage += (s, e) =>
            {
                if (e.Graphics == null) return;
                float y = 50;
                using var titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
                using var subFont = new Font("Segoe UI", 10, FontStyle.Bold);
                using var rowFont = new Font("Segoe UI", 9);

                e.Graphics.DrawString("VetLife Veterinary Clinic - Summary Report", titleFont, Brushes.Black, 50, y);
                y += 35;
                e.Graphics.DrawString(_lblSummary.Text, subFont, Brushes.DimGray, 50, y);
                y += 35;

                foreach (DataGridViewRow row in _dgvReport.Rows)
                {
                    var lineParts = new List<string>();
                    foreach (DataGridViewCell cell in row.Cells)
                        lineParts.Add(cell.Value?.ToString() ?? "");

                    e.Graphics.DrawString(string.Join("  |  ", lineParts), rowFont, Brushes.Black, 50, y);
                    y += 22;
                    if (y > e.MarginBounds.Bottom) break;
                }
            };

            using var dlg = new PrintDialog { Document = printDoc };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }
    }
}