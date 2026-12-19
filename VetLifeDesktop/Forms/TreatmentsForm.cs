using System;
using System.Drawing;
using System.Windows.Forms;
using VetLifeDesktop.DataAccess;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.Forms
{
    public class TreatmentsForm : Form
    {
        private readonly TreatmentRepository _treatRepo = new TreatmentRepository();
        private readonly AppointmentRepository _appRepo = new AppointmentRepository();
        private int _selectedId = 0;

        private readonly ComboBox _cmbPet = new ComboBox();
        private readonly TextBox _txtDiagnosis = new TextBox();
        private readonly TextBox _txtDetails = new TextBox();
        private readonly NumericUpDown _numFee = new NumericUpDown();
        private readonly CheckBox _chkNextVaccine = new CheckBox();
        private readonly DateTimePicker _dtpNextVaccine = new DateTimePicker();
        private readonly CheckBox _chkCompleteAppointment = new CheckBox();
        private readonly TextBox _txtSearch = new TextBox();
        private readonly DataGridView _dgvTreatments = new DataGridView();

        public TreatmentsForm()
        {
            BuildUI();
            LoadPets();
            LoadGrid();
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 410));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var grpForm = new GroupBox
            {
                Text = "Examination, Treatment & Vaccination",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var formTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 370,
                ColumnCount = 2,
                RowCount = 7
            };
            formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 85));
            formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

            _cmbPet.DropDownStyle = ComboBoxStyle.DropDownList;
            _txtDetails.Multiline = true;
            _numFee.Maximum = 100000;
            _numFee.DecimalPlaces = 2;

            _chkNextVaccine.Text = "Next Vaccine Date";
            _chkNextVaccine.Font = new Font("Segoe UI", 9);
            _chkNextVaccine.CheckedChanged += (s, e) => _dtpNextVaccine.Enabled = _chkNextVaccine.Checked;

            _dtpNextVaccine.Format = DateTimePickerFormat.Short;
            _dtpNextVaccine.Value = DateTime.Now.AddMonths(1);
            _dtpNextVaccine.Enabled = false;

            _chkCompleteAppointment.Text = "Mark pet's pending appointment as 'Completed'";
            _chkCompleteAppointment.Font = new Font("Segoe UI", 8.5f);
            _chkCompleteAppointment.Checked = true;

            AddRow(formTable, 0, "Patient *:", _cmbPet);
            AddRow(formTable, 1, "Diagnosis / Vaccine *:", _txtDiagnosis);
            AddRow(formTable, 2, "Procedure & Notes:", _txtDetails);
            AddRow(formTable, 3, "Fee ($):", _numFee);
            formTable.Controls.Add(_chkNextVaccine, 0, 4);
            formTable.Controls.Add(_dtpNextVaccine, 1, 4);
            formTable.Controls.Add(_chkCompleteAppointment, 1, 5);

            var pnlBtns = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlBtns.Controls.Add(CreateBtn("Save", Color.FromArgb(5, 150, 105), (s, e) => SaveTreatment()));
            pnlBtns.Controls.Add(CreateBtn("Delete", Color.FromArgb(220, 38, 38), (s, e) => DeleteTreatment()));
            pnlBtns.Controls.Add(CreateBtn("Clear", Color.Gray, (s, e) => ClearInputs()));
            formTable.Controls.Add(pnlBtns, 1, 6);

            grpForm.Controls.Add(formTable);

            var grpList = new GroupBox
            {
                Text = "Clinical Medical & Vaccination History",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var pnlSearch = new Panel { Dock = DockStyle.Top, Height = 36 };
            var lblSearch = new Label { Text = "Search (Pet / Owner / Diagnosis):", Dock = DockStyle.Left, Width = 195, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9) };
            _txtSearch.Dock = DockStyle.Fill;
            _txtSearch.Font = new Font("Segoe UI", 9.5f);
            _txtSearch.TextChanged += (s, e) => LoadGrid();
            pnlSearch.Controls.Add(_txtSearch);
            pnlSearch.Controls.Add(lblSearch);

            _dgvTreatments.Dock = DockStyle.Fill;
            _dgvTreatments.ReadOnly = true;
            _dgvTreatments.AllowUserToAddRows = false;
            _dgvTreatments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvTreatments.BackgroundColor = Color.White;
            _dgvTreatments.RowHeadersVisible = false;
            _dgvTreatments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvTreatments.Font = new Font("Segoe UI", 9);
            _dgvTreatments.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    _selectedId = Convert.ToInt32(_dgvTreatments.Rows[e.RowIndex].Cells["Id"].Value);
            };

            grpList.Controls.Add(_dgvTreatments);
            grpList.Controls.Add(pnlSearch);

            layout.Controls.Add(grpForm, 0, 0);
            layout.Controls.Add(grpList, 1, 0);
            this.Controls.Add(layout);
        }

        private void AddRow(TableLayoutPanel panel, int row, string text, Control ctrl)
        {
            var lbl = new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9) };
            ctrl.Dock = DockStyle.Fill;
            ctrl.Font = new Font("Segoe UI", 9.5f);
            panel.Controls.Add(lbl, 0, row);
            panel.Controls.Add(ctrl, 1, row);
        }

        private Button CreateBtn(string text, Color color, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Width = 85,
                Height = 32,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private void LoadPets()
        {
            _cmbPet.DataSource = _appRepo.GetPetsForCombo();
            _cmbPet.DisplayMember = "Name";
            _cmbPet.ValueMember = "Id";
        }

        private void LoadGrid()
        {
            _dgvTreatments.DataSource = _treatRepo.GetTreatmentsTable(_txtSearch.Text.Trim());
            if (_dgvTreatments.Columns.Contains("Id")) _dgvTreatments.Columns["Id"].Visible = false;
            if (_dgvTreatments.Columns.Contains("PetId")) _dgvTreatments.Columns["PetId"].Visible = false;
        }

        private void SaveTreatment()
        {
            if (_cmbPet.SelectedValue == null || string.IsNullOrWhiteSpace(_txtDiagnosis.Text))
            {
                MessageBox.Show("Please select a pet and enter Diagnosis / Vaccine name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var treatment = new Treatment
                {
                    PetId = Convert.ToInt32(_cmbPet.SelectedValue),
                    Diagnosis = _txtDiagnosis.Text.Trim(),
                    ProcedureDetails = _txtDetails.Text.Trim(),
                    Fee = _numFee.Value,
                    NextVaccineDate = _chkNextVaccine.Checked ? _dtpNextVaccine.Value.Date : null
                };

                _treatRepo.AddTreatment(treatment, _chkCompleteAppointment.Checked);

                ClearInputs();
                LoadGrid();
                MessageBox.Show("Medical / vaccination record saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteTreatment()
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Select a record from the table to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this medical record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _treatRepo.DeleteTreatment(_selectedId);
                _selectedId = 0;
                LoadGrid();
            }
        }

        private void ClearInputs()
        {
            _selectedId = 0;
            _txtDiagnosis.Clear();
            _txtDetails.Clear();
            _numFee.Value = 0;
            _chkNextVaccine.Checked = false;
        }
    }
}