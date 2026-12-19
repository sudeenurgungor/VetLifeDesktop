using System;
using System.Drawing;
using System.Windows.Forms;
using VetLifeDesktop.DataAccess;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.Forms
{
    public class CustomerPortalForm : Form
    {
        private readonly AppointmentRepository _appRepo = new AppointmentRepository();
        private readonly OwnerPetRepository _petRepo = new OwnerPetRepository();
        private readonly TreatmentRepository _treatRepo = new TreatmentRepository();
        private readonly UserRepository _userRepo = new UserRepository();

        private readonly TabControl _tabs = new TabControl();

        // Tab 1: Book Appointment
        private readonly ComboBox _cmbMyPets = new ComboBox();
        private readonly ComboBox _cmbVet = new ComboBox();
        private readonly DateTimePicker _dtpDate = new DateTimePicker();
        private readonly DateTimePicker _dtpTime = new DateTimePicker();
        private readonly TextBox _txtReason = new TextBox();
        private readonly DataGridView _dgvMyAppointments = new DataGridView();
        private int _selectedAppointmentId = 0;

        // Tab 2: My Pets
        private readonly TextBox _txtPetName = new TextBox();
        private readonly ComboBox _cmbSpecies = new ComboBox();
        private readonly TextBox _txtBreed = new TextBox();
        private readonly NumericUpDown _numAge = new NumericUpDown();
        private readonly TextBox _txtChip = new TextBox();
        private readonly DataGridView _dgvMyPets = new DataGridView();

        // Tab 3: Medical History
        private readonly DataGridView _dgvHistory = new DataGridView();

        public CustomerPortalForm()
        {
            BuildUI();
            RefreshAllCustomerData();
        }

        public void SelectTab(int index)
        {
            if (index >= 0 && index < _tabs.TabPages.Count)
                _tabs.SelectedIndex = index;
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);

            _tabs.Dock = DockStyle.Fill;
            _tabs.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            var tabAppointments = new TabPage("📅 Book & View Appointments");
            var tabPets = new TabPage("🐶 My Registered Pets");
            var tabHistory = new TabPage("💉 Medical & Vaccine History");

            BuildAppointmentsTab(tabAppointments);
            BuildPetsTab(tabPets);
            BuildHistoryTab(tabHistory);

            _tabs.TabPages.Add(tabAppointments);
            _tabs.TabPages.Add(tabPets);
            _tabs.TabPages.Add(tabHistory);

            this.Controls.Add(_tabs);
        }

        private void BuildAppointmentsTab(TabPage page)
        {
            page.BackColor = Color.FromArgb(241, 245, 249);
            page.Padding = new Padding(10);

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 390));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var grpBook = new GroupBox
            {
                Text = "Schedule a New Appointment",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var table = new TableLayoutPanel { Dock = DockStyle.Top, Height = 270, ColumnCount = 2, RowCount = 6 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _cmbMyPets.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbVet.DropDownStyle = ComboBoxStyle.DropDownList;

            _dtpDate.Format = DateTimePickerFormat.Short;
            _dtpDate.MinDate = DateTime.Today;

            _dtpTime.Format = DateTimePickerFormat.Custom;
            _dtpTime.CustomFormat = "HH:mm";
            _dtpTime.ShowUpDown = true;

            AddRow(table, 0, "Select Pet *:", _cmbMyPets);
            AddRow(table, 1, "Veterinarian *:", _cmbVet);
            AddRow(table, 2, "Date *:", _dtpDate);
            AddRow(table, 3, "Time *:", _dtpTime);
            AddRow(table, 4, "Reason / Notes *:", _txtReason);

            var pnlBtns = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlBtns.Controls.Add(CreateBtn("Book Appointment", Color.FromArgb(5, 150, 105), 145, (s, e) => BookAppointment()));
            pnlBtns.Controls.Add(CreateBtn("Cancel Selected", Color.FromArgb(220, 38, 38), 125, (s, e) => CancelMyAppointment()));
            table.Controls.Add(pnlBtns, 1, 5);

            grpBook.Controls.Add(table);

            var grpList = new GroupBox
            {
                Text = "My Appointment History",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            ConfigureGrid(_dgvMyAppointments);
            _dgvMyAppointments.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    _selectedAppointmentId = Convert.ToInt32(_dgvMyAppointments.Rows[e.RowIndex].Cells["Id"].Value);
            };
            grpList.Controls.Add(_dgvMyAppointments);

            split.Controls.Add(grpBook, 0, 0);
            split.Controls.Add(grpList, 1, 0);
            page.Controls.Add(split);
        }

        private void BuildPetsTab(TabPage page)
        {
            page.BackColor = Color.FromArgb(241, 245, 249);
            page.Padding = new Padding(10);

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var grpAdd = new GroupBox
            {
                Text = "Register a New Pet",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var table = new TableLayoutPanel { Dock = DockStyle.Top, Height = 260, ColumnCount = 2, RowCount = 6 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _cmbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbSpecies.Items.AddRange(new object[] { "Dog", "Cat", "Bird", "Rodent", "Other" });
            _cmbSpecies.SelectedIndex = 0;
            _numAge.Minimum = 0;
            _numAge.Maximum = 50;

            AddRow(table, 0, "Pet Name *:", _txtPetName);
            AddRow(table, 1, "Species *:", _cmbSpecies);
            AddRow(table, 2, "Breed:", _txtBreed);
            AddRow(table, 3, "Age:", _numAge);
            AddRow(table, 4, "Chip Number:", _txtChip);

            var btnAddPet = CreateBtn("Add My Pet", Color.FromArgb(37, 99, 235), 140, (s, e) => AddMyPet());
            table.Controls.Add(btnAddPet, 1, 5);
            grpAdd.Controls.Add(table);

            var grpList = new GroupBox
            {
                Text = "My Pets",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };
            ConfigureGrid(_dgvMyPets);
            grpList.Controls.Add(_dgvMyPets);

            split.Controls.Add(grpAdd, 0, 0);
            split.Controls.Add(grpList, 1, 0);
            page.Controls.Add(split);
        }

        private void BuildHistoryTab(TabPage page)
        {
            page.BackColor = Color.FromArgb(241, 245, 249);
            page.Padding = new Padding(10);

            var grp = new GroupBox
            {
                Text = "Treatments, Prescriptions & Upcoming Vaccinations",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };
            ConfigureGrid(_dgvHistory);
            grp.Controls.Add(_dgvHistory);
            page.Controls.Add(grp);
        }

        private void AddRow(TableLayoutPanel panel, int row, string text, Control ctrl)
        {
            var lbl = new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9) };
            ctrl.Dock = DockStyle.Fill;
            ctrl.Font = new Font("Segoe UI", 9.5f);
            panel.Controls.Add(lbl, 0, row);
            panel.Controls.Add(ctrl, 1, row);
        }

        private Button CreateBtn(string text, Color color, int width, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Width = width,
                Height = 34,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private void ConfigureGrid(DataGridView dgv)
        {
            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Font = new Font("Segoe UI", 9);
        }

        private void RefreshAllCustomerData()
        {
            if (Session.CurrentOwner == null) return;
            int ownerId = Session.CurrentOwner.Id;

            _cmbMyPets.DataSource = _appRepo.GetPetsForOwnerCombo(ownerId);
            _cmbMyPets.DisplayMember = "Name";
            _cmbMyPets.ValueMember = "Id";

            _cmbVet.DataSource = _userRepo.GetAllVets();
            _cmbVet.DisplayMember = "FullName";
            _cmbVet.ValueMember = "Id";

            _dgvMyAppointments.DataSource = _appRepo.GetAppointmentsByOwnerTable(ownerId);
            if (_dgvMyAppointments.Columns.Contains("Id")) _dgvMyAppointments.Columns["Id"].Visible = false;

            _dgvMyPets.DataSource = _petRepo.GetPetsByOwnerTable(ownerId);
            if (_dgvMyPets.Columns.Contains("Id")) _dgvMyPets.Columns["Id"].Visible = false;

            _dgvHistory.DataSource = _treatRepo.GetTreatmentsByOwnerTable(ownerId);
        }

        private void BookAppointment()
        {
            if (_cmbMyPets.SelectedValue == null)
            {
                MessageBox.Show("Please register a pet in the 'My Registered Pets' tab before booking.", "No Pet Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tabs.SelectedIndex = 1;
                return;
            }
            if (_cmbVet.SelectedValue == null || string.IsNullOrWhiteSpace(_txtReason.Text))
            {
                MessageBox.Show("Please select a veterinarian and enter the reason for your visit.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int petId = Convert.ToInt32(_cmbMyPets.SelectedValue);
                int vetId = Convert.ToInt32(_cmbVet.SelectedValue);
                DateTime fullDate = _dtpDate.Value.Date.Add(_dtpTime.Value.TimeOfDay);

                if (fullDate < DateTime.Now)
                {
                    MessageBox.Show("Please choose a future date and time.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_appRepo.HasConflict(vetId, fullDate))
                {
                    MessageBox.Show("The selected veterinarian already has an appointment within ±30 minutes of this time. Please pick another slot.", "Time Slot Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _appRepo.AddAppointment(new Appointment
                {
                    PetId = petId,
                    VetId = vetId,
                    AppointmentDate = fullDate,
                    Reason = _txtReason.Text.Trim(),
                    Status = "Pending"
                });

                _txtReason.Clear();
                RefreshAllCustomerData();
                MessageBox.Show("Your appointment has been booked!", "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Booking error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelMyAppointment()
        {
            if (_selectedAppointmentId == 0)
            {
                MessageBox.Show("Please select an appointment from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Do you want to cancel the selected appointment?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _appRepo.CancelAppointment(_selectedAppointmentId);
                _selectedAppointmentId = 0;
                RefreshAllCustomerData();
            }
        }

        private void AddMyPet()
        {
            if (Session.CurrentOwner == null || string.IsNullOrWhiteSpace(_txtPetName.Text))
            {
                MessageBox.Show("Please enter your pet's name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _petRepo.AddPet(new Pet
                {
                    OwnerId = Session.CurrentOwner.Id,
                    Name = _txtPetName.Text.Trim(),
                    Species = _cmbSpecies.SelectedItem?.ToString() ?? "Dog",
                    Breed = _txtBreed.Text.Trim(),
                    Age = (int)_numAge.Value,
                    ChipNumber = _txtChip.Text.Trim()
                });

                _txtPetName.Clear();
                _txtBreed.Clear();
                _numAge.Value = 0;
                _txtChip.Clear();
                RefreshAllCustomerData();
                MessageBox.Show("Pet registered! You can now book an appointment for this pet.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding pet: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}