using System;
using System.Drawing;
using System.Windows.Forms;
using VetLifeDesktop.DataAccess;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.Forms
{
    public class OwnersPetsForm : Form
    {
        private readonly OwnerPetRepository _repo = new OwnerPetRepository();
        private int _selectedOwnerId = 0;
        private int _selectedPetId = 0;

        private readonly TextBox _txtOwnerName = new TextBox();
        private readonly TextBox _txtPhone = new TextBox();
        private readonly TextBox _txtEmail = new TextBox();
        private readonly TextBox _txtAddress = new TextBox();
        private readonly TextBox _txtPortalUsername = new TextBox();
        private readonly TextBox _txtOwnerSearch = new TextBox();
        private readonly DataGridView _dgvOwners = new DataGridView();

        private readonly ComboBox _cmbOwner = new ComboBox();
        private readonly TextBox _txtPetName = new TextBox();
        private readonly ComboBox _cmbSpecies = new ComboBox();
        private readonly TextBox _txtBreed = new TextBox();
        private readonly NumericUpDown _numAge = new NumericUpDown();
        private readonly TextBox _txtChip = new TextBox();
        private readonly RadioButton _rbAll = new RadioButton { Text = "All", Checked = true, AutoSize = true };
        private readonly RadioButton _rbCat = new RadioButton { Text = "Cat", AutoSize = true };
        private readonly RadioButton _rbDog = new RadioButton { Text = "Dog", AutoSize = true };
        private readonly DataGridView _dgvPets = new DataGridView();

        public OwnersPetsForm()
        {
            BuildUI();
            RefreshAllData();
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);

            var mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));

            // LEFT: OWNER MANAGEMENT
            var grpOwner = new GroupBox
            {
                Text = "1. Pet Owner (Customer) Management",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            var ownerFormPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 225,
                ColumnCount = 2,
                RowCount = 6
            };
            ownerFormPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            ownerFormPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddFormRow(ownerFormPanel, 0, "Full Name *:", _txtOwnerName);
            AddFormRow(ownerFormPanel, 1, "Phone *:", _txtPhone);
            AddFormRow(ownerFormPanel, 2, "Email:", _txtEmail);
            AddFormRow(ownerFormPanel, 3, "Address:", _txtAddress);
            AddFormRow(ownerFormPanel, 4, "Portal Username:", _txtPortalUsername);

            var pnlOwnerBtns = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlOwnerBtns.Controls.Add(CreateBtn("Add", Color.FromArgb(5, 150, 105), (s, e) => SaveOwner(false)));
            pnlOwnerBtns.Controls.Add(CreateBtn("Update", Color.FromArgb(37, 99, 235), (s, e) => SaveOwner(true)));
            pnlOwnerBtns.Controls.Add(CreateBtn("Delete", Color.FromArgb(220, 38, 38), (s, e) => DeleteOwner()));
            pnlOwnerBtns.Controls.Add(CreateBtn("Clear", Color.Gray, (s, e) => ClearOwnerInputs()));
            ownerFormPanel.Controls.Add(pnlOwnerBtns, 1, 5);

            var pnlSearch = new Panel { Dock = DockStyle.Top, Height = 35 };
            var lblSearch = new Label { Text = "Search (Name/Tel):", Dock = DockStyle.Left, Width = 120, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9) };
            _txtOwnerSearch.Dock = DockStyle.Fill;
            _txtOwnerSearch.Font = new Font("Segoe UI", 9.5f);
            _txtOwnerSearch.TextChanged += (s, e) => _dgvOwners.DataSource = _repo.GetOwnersTable(_txtOwnerSearch.Text.Trim());
            pnlSearch.Controls.Add(_txtOwnerSearch);
            pnlSearch.Controls.Add(lblSearch);

            ConfigureGrid(_dgvOwners);
            _dgvOwners.CellClick += DgvOwners_CellClick;

            grpOwner.Controls.Add(_dgvOwners);
            grpOwner.Controls.Add(pnlSearch);
            grpOwner.Controls.Add(ownerFormPanel);

            // RIGHT: PET MANAGEMENT
            var grpPet = new GroupBox
            {
                Text = "2. Patient (Pet) Records",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            var petFormPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 250,
                ColumnCount = 2,
                RowCount = 7
            };
            petFormPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            petFormPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _cmbOwner.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbSpecies.Items.AddRange(new object[] { "Dog", "Cat", "Bird", "Rodent", "Other" });
            _cmbSpecies.SelectedIndex = 0;
            _numAge.Minimum = 0;
            _numAge.Maximum = 50;

            AddFormRow(petFormPanel, 0, "Owner *:", _cmbOwner);
            AddFormRow(petFormPanel, 1, "Pet Name *:", _txtPetName);
            AddFormRow(petFormPanel, 2, "Species *:", _cmbSpecies);
            AddFormRow(petFormPanel, 3, "Breed:", _txtBreed);
            AddFormRow(petFormPanel, 4, "Age:", _numAge);
            AddFormRow(petFormPanel, 5, "Chip No:", _txtChip);

            var pnlPetBtns = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlPetBtns.Controls.Add(CreateBtn("Add", Color.FromArgb(5, 150, 105), (s, e) => SavePet(false)));
            pnlPetBtns.Controls.Add(CreateBtn("Update", Color.FromArgb(37, 99, 235), (s, e) => SavePet(true)));
            pnlPetBtns.Controls.Add(CreateBtn("Delete", Color.FromArgb(220, 38, 38), (s, e) => DeletePet()));
            pnlPetBtns.Controls.Add(CreateBtn("Clear", Color.Gray, (s, e) => ClearPetInputs()));
            petFormPanel.Controls.Add(pnlPetBtns, 1, 6);

            var pnlFilter = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 35, Font = new Font("Segoe UI", 9) };
            pnlFilter.Controls.Add(new Label { Text = "Species Filter:", AutoSize = true, Padding = new Padding(0, 4, 8, 0) });
            _rbAll.CheckedChanged += (s, e) => { if (_rbAll.Checked) LoadPetsGrid("All"); };
            _rbCat.CheckedChanged += (s, e) => { if (_rbCat.Checked) LoadPetsGrid("Cat"); };
            _rbDog.CheckedChanged += (s, e) => { if (_rbDog.Checked) LoadPetsGrid("Dog"); };
            pnlFilter.Controls.AddRange(new Control[] { _rbAll, _rbCat, _rbDog });

            ConfigureGrid(_dgvPets);
            _dgvPets.CellClick += DgvPets_CellClick;

            grpPet.Controls.Add(_dgvPets);
            grpPet.Controls.Add(pnlFilter);
            grpPet.Controls.Add(petFormPanel);

            mainSplit.Controls.Add(grpOwner, 0, 0);
            mainSplit.Controls.Add(grpPet, 1, 0);
            this.Controls.Add(mainSplit);
        }

        private void AddFormRow(TableLayoutPanel panel, int row, string labelText, Control input)
        {
            var lbl = new Label { Text = labelText, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9) };
            input.Dock = DockStyle.Fill;
            input.Font = new Font("Segoe UI", 9.5f);
            panel.Controls.Add(lbl, 0, row);
            panel.Controls.Add(input, 1, row);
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
                Height = 30,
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

        private void RefreshAllData()
        {
            _dgvOwners.DataSource = _repo.GetOwnersTable();
            if (_dgvOwners.Columns.Contains("Id")) _dgvOwners.Columns["Id"].Visible = false;

            _cmbOwner.DataSource = null;
            _cmbOwner.DataSource = _repo.GetOwnersList();
            _cmbOwner.DisplayMember = "FullName";
            _cmbOwner.ValueMember = "Id";

            LoadPetsGrid("All");
        }

        private void LoadPetsGrid(string filter)
        {
            _dgvPets.DataSource = _repo.GetPetsTable(filter);
            if (_dgvPets.Columns.Contains("Id")) _dgvPets.Columns["Id"].Visible = false;
            if (_dgvPets.Columns.Contains("OwnerId")) _dgvPets.Columns["OwnerId"].Visible = false;
        }

        private void SaveOwner(bool isUpdate)
        {
            if (isUpdate && _selectedOwnerId == 0)
            {
                MessageBox.Show("Please select an owner from the table to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtOwnerName.Text) || string.IsNullOrWhiteSpace(_txtPhone.Text))
            {
                MessageBox.Show("Full Name and Phone are required.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var owner = new Owner
                {
                    Id = _selectedOwnerId,
                    FullName = _txtOwnerName.Text.Trim(),
                    Phone = _txtPhone.Text.Trim(),
                    Email = _txtEmail.Text.Trim(),
                    Address = _txtAddress.Text.Trim(),
                    Username = _txtPortalUsername.Text.Trim()
                };

                if (isUpdate) _repo.UpdateOwner(owner);
                else _repo.AddOwner(owner);

                ClearOwnerInputs();
                RefreshAllData();
                MessageBox.Show(isUpdate ? "Owner updated." : "New owner added (Default portal password: 1234).", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteOwner()
        {
            if (_selectedOwnerId == 0) return;
            if (MessageBox.Show("Deleting this owner will also delete their pets. Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repo.DeleteOwner(_selectedOwnerId);
                ClearOwnerInputs();
                RefreshAllData();
            }
        }

        private void DgvOwners_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _dgvOwners.Rows[e.RowIndex];
            _selectedOwnerId = Convert.ToInt32(row.Cells["Id"].Value);
            _txtOwnerName.Text = row.Cells["Full Name"].Value?.ToString() ?? "";
            _txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            _txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            _txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            _txtPortalUsername.Text = row.Cells["Portal Username"].Value?.ToString() ?? "";
        }

        private void ClearOwnerInputs()
        {
            _selectedOwnerId = 0;
            _txtOwnerName.Clear();
            _txtPhone.Clear();
            _txtEmail.Clear();
            _txtAddress.Clear();
            _txtPortalUsername.Clear();
        }

        private void SavePet(bool isUpdate)
        {
            if (isUpdate && _selectedPetId == 0)
            {
                MessageBox.Show("Please select a pet from the table to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_cmbOwner.SelectedValue == null || string.IsNullOrWhiteSpace(_txtPetName.Text))
            {
                MessageBox.Show("Please select an owner and enter the pet name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var pet = new Pet
                {
                    Id = _selectedPetId,
                    OwnerId = Convert.ToInt32(_cmbOwner.SelectedValue),
                    Name = _txtPetName.Text.Trim(),
                    Species = _cmbSpecies.SelectedItem?.ToString() ?? "Dog",
                    Breed = _txtBreed.Text.Trim(),
                    Age = (int)_numAge.Value,
                    ChipNumber = _txtChip.Text.Trim()
                };

                if (isUpdate) _repo.UpdatePet(pet);
                else _repo.AddPet(pet);

                ClearPetInputs();
                LoadPetsGrid("All");
                _rbAll.Checked = true;
                MessageBox.Show(isUpdate ? "Pet record updated." : "New pet registered.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeletePet()
        {
            if (_selectedPetId == 0) return;
            if (MessageBox.Show("Delete the selected pet record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repo.DeletePet(_selectedPetId);
                ClearPetInputs();
                LoadPetsGrid("All");
            }
        }

        private void DgvPets_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _dgvPets.Rows[e.RowIndex];
            _selectedPetId = Convert.ToInt32(row.Cells["Id"].Value);
            _cmbOwner.SelectedValue = Convert.ToInt32(row.Cells["OwnerId"].Value);
            _txtPetName.Text = row.Cells["Pet Name"].Value?.ToString() ?? "";
            _cmbSpecies.SelectedItem = row.Cells["Species"].Value?.ToString() ?? "Dog";
            _txtBreed.Text = row.Cells["Breed"].Value?.ToString() ?? "";
            _numAge.Value = Convert.ToDecimal(row.Cells["Age"].Value ?? 0);
            _txtChip.Text = row.Cells["Chip No"].Value?.ToString() ?? "";
        }

        private void ClearPetInputs()
        {
            _selectedPetId = 0;
            _txtPetName.Clear();
            _txtBreed.Clear();
            _numAge.Value = 0;
            _txtChip.Clear();
        }
    }
}