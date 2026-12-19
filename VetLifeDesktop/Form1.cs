using System;
using System.Drawing;
using System.Windows.Forms;
using VetLifeDesktop.DataAccess;
using VetLifeDesktop.Forms;
using VetLifeDesktop.Models;

namespace VetLifeDesktop
{
    public partial class Form1 : Form
    {
        private readonly DashboardRepository _dashboardRepo = new DashboardRepository();
        private Form? _activeChildForm = null;

        private readonly MenuStrip _menuStrip = new MenuStrip();
        private readonly Panel _pnlSidebar = new Panel();
        private readonly Panel _pnlMain = new Panel();

        public Form1()
        {
            InitializeComponent();
            SetupLayout();

            if (Session.IsCustomer)
            {
                BuildCustomerMenuAndSidebar();
                var portal = new CustomerPortalForm();
                OpenChildForm(portal);
            }
            else
            {
                BuildStaffMenuStrip();
                BuildStaffSidebar();
                LoadDashboardView();
            }
        }

        private void SetupLayout()
        {
            this.Controls.Clear();
            this.Text = Session.IsCustomer
                ? "VetLife - Pet Owner Self-Service Portal"
                : "VetLife - Veterinary Clinic Management System";
            this.Size = new Size(1250, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            _pnlMain.Dock = DockStyle.Fill;
            _pnlMain.BackColor = Color.FromArgb(241, 245, 249);

            _pnlSidebar.Dock = DockStyle.Left;
            _pnlSidebar.Width = 230;
            _pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);

            _menuStrip.Dock = DockStyle.Top;

            this.Controls.Add(_pnlMain);
            this.Controls.Add(_pnlSidebar);
            this.Controls.Add(_menuStrip);
            this.MainMenuStrip = _menuStrip;
        }

        // --- CUSTOMER PORTAL NAVIGATION ---
        private void BuildCustomerMenuAndSidebar()
        {
            _menuStrip.Items.Clear();
            var menuAccount = new ToolStripMenuItem("Account");
            menuAccount.DropDownItems.Add("Logout", null, (s, e) => Application.Restart());
            _menuStrip.Items.Add(menuAccount);

            _pnlSidebar.Controls.Clear();
            _pnlSidebar.Padding = new Padding(12);

            var lblBrand = new Label
            {
                Text = "🐾 VetLife Portal",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 45
            };

            string ownerName = Session.CurrentOwner?.FullName ?? "Customer";
            var lblUser = new Label
            {
                Text = $"Welcome, {ownerName}\nRole: Pet Owner",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Dock = DockStyle.Top,
                Height = 50
            };

            var btnLogout = CreateNavButton("🚪 Logout", Color.FromArgb(185, 28, 28));
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Click += (s, e) => Application.Restart();

            var btnHistory = CreateNavButton("💉 Medical History");
            btnHistory.Click += (s, e) => SwitchCustomerTab(2);

            var btnPets = CreateNavButton("🐶 My Pets");
            btnPets.Click += (s, e) => SwitchCustomerTab(1);

            var btnBook = CreateNavButton("📅 Book Appointment");
            btnBook.Click += (s, e) => SwitchCustomerTab(0);

            _pnlSidebar.Controls.Add(btnHistory);
            _pnlSidebar.Controls.Add(btnPets);
            _pnlSidebar.Controls.Add(btnBook);
            _pnlSidebar.Controls.Add(lblUser);
            _pnlSidebar.Controls.Add(lblBrand);
            _pnlSidebar.Controls.Add(btnLogout);
        }

        private void SwitchCustomerTab(int tabIndex)
        {
            if (_activeChildForm is CustomerPortalForm portal)
            {
                portal.SelectTab(tabIndex);
            }
            else
            {
                var newPortal = new CustomerPortalForm();
                newPortal.SelectTab(tabIndex);
                OpenChildForm(newPortal);
            }
        }

        // --- STAFF (ADMIN / VETERINARIAN) NAVIGATION ---
        private void BuildStaffMenuStrip()
        {
            _menuStrip.Items.Clear();

            var menuSystem = new ToolStripMenuItem("System");
            menuSystem.DropDownItems.Add("Dashboard Overview", null, (s, e) => LoadDashboardView());
            menuSystem.DropDownItems.Add(new ToolStripSeparator());
            menuSystem.DropDownItems.Add("Logout", null, (s, e) => Application.Restart());

            var menuModules = new ToolStripMenuItem("Modules");
            menuModules.DropDownItems.Add("Owners & Patients", null, (s, e) => OpenChildForm(new OwnersPetsForm()));
            menuModules.DropDownItems.Add("Appointments", null, (s, e) => OpenChildForm(new AppointmentsForm()));
            menuModules.DropDownItems.Add("Treatments & Vaccines", null, (s, e) => OpenChildForm(new TreatmentsForm()));
            menuModules.DropDownItems.Add("Reports & Export", null, (s, e) => OpenReportsWithRoleCheck());

            _menuStrip.Items.Add(menuSystem);
            _menuStrip.Items.Add(menuModules);
        }

        private void BuildStaffSidebar()
        {
            _pnlSidebar.Controls.Clear();
            _pnlSidebar.Padding = new Padding(12);

            var lblBrand = new Label
            {
                Text = "🐾 VetLife Clinic",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 45
            };

            string userName = Session.CurrentUser?.FullName ?? "Staff";
            string userRole = Session.CurrentUser?.Role ?? "Veterinarian";

            var lblUser = new Label
            {
                Text = $"Active: {userName}\nRole: {userRole}",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Dock = DockStyle.Top,
                Height = 50
            };

            var btnLogout = CreateNavButton("🚪 Logout", Color.FromArgb(185, 28, 28));
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Click += (s, e) => Application.Restart();

            var btnReports = CreateNavButton("📊 Reports & Revenue");
            btnReports.Click += (s, e) => OpenReportsWithRoleCheck();

            var btnTreatments = CreateNavButton("💉 Treatments & Vaccines");
            btnTreatments.Click += (s, e) => OpenChildForm(new TreatmentsForm());

            var btnAppointments = CreateNavButton("📅 Appointments");
            btnAppointments.Click += (s, e) => OpenChildForm(new AppointmentsForm());

            var btnOwnersPets = CreateNavButton("🐶 Owners & Patients");
            btnOwnersPets.Click += (s, e) => OpenChildForm(new OwnersPetsForm());

            var btnDashboard = CreateNavButton("🏠 Dashboard");
            btnDashboard.Click += (s, e) => LoadDashboardView();

            _pnlSidebar.Controls.Add(btnReports);
            _pnlSidebar.Controls.Add(btnTreatments);
            _pnlSidebar.Controls.Add(btnAppointments);
            _pnlSidebar.Controls.Add(btnOwnersPets);
            _pnlSidebar.Controls.Add(btnDashboard);
            _pnlSidebar.Controls.Add(lblUser);
            _pnlSidebar.Controls.Add(lblBrand);
            _pnlSidebar.Controls.Add(btnLogout);
        }

        private void OpenReportsWithRoleCheck()
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Financial reports are restricted to Administrators only.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenChildForm(new ReportsForm());
        }

        private Button CreateNavButton(string text, Color? bgColor = null)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = bgColor ?? Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public void OpenChildForm(Form childForm)
        {
            _activeChildForm?.Close();
            _activeChildForm = childForm;

            _pnlMain.Controls.Clear();
            _pnlMain.Padding = new Padding(15);
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            _pnlMain.Controls.Add(childForm);
            childForm.Show();
        }

        public void LoadDashboardView()
        {
            _activeChildForm?.Close();
            _pnlMain.Controls.Clear();
            _pnlMain.Padding = new Padding(20);

            try
            {
                DashboardStats stats = _dashboardRepo.GetStats();

                var lblTitle = new Label
                {
                    Text = "Clinic Overview Dashboard",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Dock = DockStyle.Top,
                    Height = 45
                };

                var cardsPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 120,
                    FlowDirection = FlowDirection.LeftToRight
                };

                cardsPanel.Controls.Add(CreateStatCard("Total Owners", stats.TotalOwners.ToString(), Color.FromArgb(37, 99, 235)));
                cardsPanel.Controls.Add(CreateStatCard("Registered Pets", stats.TotalPets.ToString(), Color.FromArgb(5, 150, 105)));
                cardsPanel.Controls.Add(CreateStatCard("Pending Appointments", stats.PendingAppointments.ToString(), Color.FromArgb(217, 119, 6)));

                string revenueText = Session.IsAdmin ? $"${stats.TotalRevenue:N2}" : "Admin Only";
                cardsPanel.Controls.Add(CreateStatCard("Total Clinic Revenue", revenueText, Color.FromArgb(124, 58, 237)));

                var lblGridHeader = new Label
                {
                    Text = "Upcoming & Recent Appointments",
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Dock = DockStyle.Top,
                    Height = 35
                };

                var dgvAppointments = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    DataSource = _dashboardRepo.GetUpcomingAppointments(),
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    RowHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
                };

                _pnlMain.Controls.Add(dgvAppointments);
                _pnlMain.Controls.Add(lblGridHeader);
                _pnlMain.Controls.Add(cardsPanel);
                _pnlMain.Controls.Add(lblTitle);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dashboard error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateStatCard(string title, string value, Color accentColor)
        {
            var card = new Panel
            {
                Width = 215,
                Height = 100,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 10),
                Padding = new Padding(12)
            };

            var topBar = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = accentColor };
            var lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.Gray, Dock = DockStyle.Top, Height = 28 };
            var lblValue = new Label { Text = value, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), Dock = DockStyle.Fill };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            card.Controls.Add(topBar);
            return card;
        }
    }
}