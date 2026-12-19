using System;
using System.Drawing;
using System.Windows.Forms;
using VetLifeDesktop.DataAccess;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.Forms
{
    public class AppointmentsForm : Form
    {
        private readonly AppointmentRepository _appRepo = new AppointmentRepository();
        private readonly UserRepository _userRepo = new UserRepository();
        private int _selectedId = 0;

        private readonly ComboBox _cmbPet = new ComboBox();
        private readonly ComboBox _cmbVet = new ComboBox();
        private readonly DateTimePicker _dtpDate = new DateTimePicker();
        private readonly DateTimePicker _dtpTime = new DateTimePicker();
        private readonly TextBox _txtReason = new TextBox();
        private readonly ComboBox _cmbStatus = new ComboBox();
        private readonly CheckBox _chkOnlyPending = new CheckBox();
        private readonly DataGridView _dgvAppointments = new DataGridView();

        public AppointmentsForm()
        {
            BuildUI();
            LoadCombos();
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
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 390));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var grpForm = new GroupBox
            {
                Text = "Schedule & Manage Appointments",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var formTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 310,
                ColumnCount = 2,
                RowCount = 7
            };
            formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _cmbPet.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbVet.DropDownStyle = ComboBoxStyle.DropDownList;

            _dtpDate.Format = DateTimePickerFormat.Short;
            _dtpTime.Format = DateTimePickerFormat.Custom;
            _dtpTime.CustomFormat = "HH:mm";
            _dtpTime.ShowUpDown = true;

            _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbStatus.Items.AddRange(new object[] { "Pending", "Completed", "Cancelled" });
            _cmbStatus.SelectedIndex = 0;

            AddRow(formTable, 0, "Patient *:", _cmbPet);
            AddRow(formTable, 1, "Veterinarian *:", _cmbVet);
            AddRow(formTable, 2, "Date *:", _dtpDate);
            AddRow(formTable, 3, "Time *:", _dtpTime);
            AddRow(formTable, 4, "Reason *:", _txtReason);
            AddRow(formTable, 5, "Status:", _cmbStatus);

            var pnlButtons = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlButtons.Controls.Add(CreateBtn("Create", Color.FromArgb(5, 150, 105), (s, e) => SaveAppointment(false)));
            pnlButtons.Controls.Add(CreateBtn("Update", Color.FromArgb(37, 99, 235), (s, e) => SaveAppointment(true)));
            pnlButtons.Controls.Add(CreateBtn("Delete", Color.FromArgb(220, 38, 38), (s, e) => DeleteAppointment()));
            pnlButtons.Controls.Add(CreateBtn("Clear", Color.Gray, (s, e) => ClearInputs()));
            formTable.Controls.Add(pnlButtons, 1, 6);

            grpForm.Controls.Add(formTable);

            var grpList = new GroupBox
            {
                Text = "Clinic Appointment Schedule",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var pnlTopFilter = new Panel { Dock = DockStyle.Top, Height = 35 };
            _chkOnlyPending.Text = "Show only 'Pending' appointments";
            _chkOnlyPending.Font = new Font("Segoe UI", 9.5f);
            _chkOnlyPending.AutoSize = true;
            _chkOnlyPending.CheckedChanged += (s, e) => LoadGrid();
            pnlTopFilter.Controls.Add(_chkOnlyPending);

            _dgvAppointments.Dock = DockStyle.Fill;
            _dgvAppointments.ReadOnly = true;
            _dgvAppointments.AllowUserToAddRows = false;
            _dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvAppointments.BackgroundColor = Color.White;
            _dgvAppointments.RowHeadersVisible = false;
            _dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvAppointments.Font = new Font("Segoe UI", 9);
            _dgvAppointments.CellClick += DgvAppointments_CellClick;

            grpList.Controls.Add(_dgvAppointments);
            grpList.Controls.Add(pnlTopFilter);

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
                Width = 75,
                Height = 32,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private void LoadCombos()
        {
            _cmbPet.DataSource = _appRepo.GetPetsForCombo();
            _cmbPet.DisplayMember = "Name";
            _cmbPet.ValueMember = "Id";

            _cmbVet.DataSource = _userRepo.GetAllVets();
            _cmbVet.DisplayMember = "FullName";
            _cmbVet.ValueMember = "Id";
        }

        private void LoadGrid()
        {
            _dgvAppointments.DataSource = _appRepo.GetAppointmentsTable(_chkOnlyPending.Checked);
            if (_dgvAppointments.Columns.Contains("Id")) _dgvAppointments.Columns["Id"].Visible = false;
            if (_dgvAppointments.Columns.Contains("PetId")) _dgvAppointments.Columns["PetId"].Visible = false;
            if (_dgvAppointments.Columns.Contains("VetId")) _dgvAppointments.Columns["VetId"].Visible = false;
        }

        private void SaveAppointment(bool isUpdate)
        {
            if (isUpdate && _selectedId == 0)
            {
                MessageBox.Show("Select an appointment from the table to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_cmbPet.SelectedValue == null || _cmbVet.SelectedValue == null || string.IsNullOrWhiteSpace(_txtReason.Text))
            {
                MessageBox.Show("Please fill in Patient, Veterinarian, and Reason fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int petId = Convert.ToInt32(_cmbPet.SelectedValue);
                int vetId = Convert.ToInt32(_cmbVet.SelectedValue);
                DateTime fullDateTime = _dtpDate.Value.Date.Add(_dtpTime.Value.TimeOfDay);
                string status = _cmbStatus.SelectedItem?.ToString() ?? "Pending";

                if (status == "Pending" && _appRepo.HasConflict(vetId, fullDateTime, isUpdate ? _selectedId : 0))
                {
                    MessageBox.Show("This veterinarian already has a pending appointment within ±30 minutes!", "Schedule Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var appointment = new Appointment
                {
                    Id = _selectedId,
                    PetId = petId,
                    VetId = vetId,
                    AppointmentDate = fullDateTime,
                    Reason = _txtReason.Text.Trim(),
                    Status = status
                };

                if (isUpdate) _appRepo.UpdateAppointment(appointment);
                else _appRepo.AddAppointment(appointment);

                ClearInputs();
                LoadGrid();
                MessageBox.Show(isUpdate ? "Appointment updated." : "Appointment created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving appointment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteAppointment()
        {
            if (_selectedId == 0) return;
            if (MessageBox.Show("Delete the selected appointment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _appRepo.DeleteAppointment(_selectedId);
                ClearInputs();
                LoadGrid();
            }
        }

        private void DgvAppointments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _dgvAppointments.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            _cmbPet.SelectedValue = Convert.ToInt32(row.Cells["PetId"].Value);
            _cmbVet.SelectedValue = Convert.ToInt32(row.Cells["VetId"].Value);
            _txtReason.Text = row.Cells["Reason / Symptoms"].Value?.ToString() ?? "";
            _cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "Pending";

            if (DateTime.TryParse(row.Cells["Date & Time"].Value?.ToString(), out DateTime dt))
            {
                _dtpDate.Value = dt.Date;
                _dtpTime.Value = dt;
            }
        }

        private void ClearInputs()
        {
            _selectedId = 0;
            _txtReason.Clear();
            _cmbStatus.SelectedIndex = 0;
            _dtpDate.Value = DateTime.Now;
            _dtpTime.Value = DateTime.Now;
        }
    }
}