using System;
using System.Drawing;
using System.Windows.Forms;
using VetLifeDesktop.DataAccess;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();

        // Login Controls
        private readonly RadioButton _rbStaff = new RadioButton { Text = "Veterinarian / Admin", Checked = true, AutoSize = true };
        private readonly RadioButton _rbCustomer = new RadioButton { Text = "Pet Owner (Customer)", AutoSize = true };
        private readonly TextBox _txtUsername = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly CheckBox _chkShowPass = new CheckBox { Text = "Show Password", AutoSize = true };

        // View Containers
        private readonly Panel _pnlCenterBox = new Panel();
        private readonly Panel _pnlLoginView = new Panel();
        private readonly Panel _pnlRegisterView = new Panel();

        // Registration Controls
        private readonly TextBox _txtRegName = new TextBox();
        private readonly TextBox _txtRegPhone = new TextBox();
        private readonly TextBox _txtRegEmail = new TextBox();
        private readonly TextBox _txtRegAddress = new TextBox();
        private readonly TextBox _txtRegUser = new TextBox();
        private readonly TextBox _txtRegPass = new TextBox();

        public LoginForm()
        {
            InitializeComponent();
            BuildModernLoginUI();
        }

        private void BuildModernLoginUI()
        {
            this.Controls.Clear();
            this.Text = "VetLife - Clinic & Patient Portal Login";
            this.Size = new Size(1040, 650);
            this.MinimumSize = new Size(960, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // LEFT BRANDING PANEL
            var pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                BackColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(35)
            };

            var lblLogo = new Label
            {
                Text = "🐾 VetLife",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60
            };

            var lblSubtitle = new Label
            {
                Text = "Veterinary Clinic Management\n& Online Appointment System",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                Dock = DockStyle.Top,
                Height = 65
            };

            var lblFeatures = new Label
            {
                Text = "✔ For Veterinarians & Admins:\n   Manage patients, appointments,\n   treatments, and financial reports.\n\n✔ For Pet Owners (Customers):\n   Register your pets, book online\n   appointments, and view medical\n   & vaccination records.",
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 10.5f),
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 25, 0, 0)
            };

            pnlLeft.Controls.Add(lblFeatures);
            pnlLeft.Controls.Add(lblSubtitle);
            pnlLeft.Controls.Add(lblLogo);

            // RIGHT CONTAINER (Keeps login box centered at any screen size)
            var pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            _pnlCenterBox.Size = new Size(460, 470);
            pnlRight.Resize += (s, e) =>
            {
                _pnlCenterBox.Location = new Point(
                    Math.Max(20, (pnlRight.Width - _pnlCenterBox.Width) / 2),
                    Math.Max(20, (pnlRight.Height - _pnlCenterBox.Height) / 2)
                );
            };

            BuildSignInPanel();
            BuildRegisterPanel();

            _pnlRegisterView.Visible = false;
            _pnlCenterBox.Controls.Add(_pnlLoginView);
            _pnlCenterBox.Controls.Add(_pnlRegisterView);
            pnlRight.Controls.Add(_pnlCenterBox);

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
        }

        private void BuildSignInPanel()
        {
            _pnlLoginView.Dock = DockStyle.Fill;

            var lblHeader = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(10, 10),
                AutoSize = true
            };

            var lblSub = new Label
            {
                Text = "Select your account type and sign in to continue",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.Gray,
                Location = new Point(12, 52),
                AutoSize = true
            };

            var grpRole = new GroupBox
            {
                Text = "Login Portal",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(12, 90),
                Size = new Size(435, 64)
            };
            _rbStaff.Font = new Font("Segoe UI", 10f);
            _rbStaff.Location = new Point(18, 26);
            _rbCustomer.Font = new Font("Segoe UI", 10f);
            _rbCustomer.Location = new Point(220, 26);

            grpRole.Controls.Add(_rbStaff);
            grpRole.Controls.Add(_rbCustomer);

            var lblUser = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(12, 172),
                AutoSize = true
            };
            _txtUsername.Font = new Font("Segoe UI", 11.5f);
            _txtUsername.Location = new Point(12, 198);
            _txtUsername.Width = 435;

            var lblPass = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(12, 245),
                AutoSize = true
            };
            _txtPassword.Font = new Font("Segoe UI", 11.5f);
            _txtPassword.Location = new Point(12, 271);
            _txtPassword.Width = 435;
            _txtPassword.UseSystemPasswordChar = true;

            _chkShowPass.Font = new Font("Segoe UI", 9.5f);
            _chkShowPass.Location = new Point(12, 312);
            _chkShowPass.CheckedChanged += (s, e) => _txtPassword.UseSystemPasswordChar = !_chkShowPass.Checked;

            var btnLogin = new Button
            {
                Text = "Sign In",
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                Location = new Point(12, 350),
                Size = new Size(435, 46),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            this.AcceptButton = btnLogin;

            var btnGoRegister = new LinkLabel
            {
                Text = "New Pet Owner? Create a Customer Account",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(12, 412),
                AutoSize = true
            };
            btnGoRegister.Click += (s, e) =>
            {
                _pnlLoginView.Visible = false;
                _pnlRegisterView.Visible = true;
            };

            _pnlLoginView.Controls.AddRange(new Control[]
            {
                lblHeader, lblSub, grpRole, lblUser, _txtUsername, lblPass, _txtPassword,
                _chkShowPass, btnLogin, btnGoRegister
            });
        }

        private void BuildRegisterPanel()
        {
            _pnlRegisterView.Dock = DockStyle.Fill;

            var lblTitle = new Label
            {
                Text = "Create Customer Account",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(10, 8),
                AutoSize = true
            };

            int y = 58;
            AddRegField("Full Name *:", _txtRegName, ref y);
            AddRegField("Phone Number *:", _txtRegPhone, ref y);
            AddRegField("Email:", _txtRegEmail, ref y);
            AddRegField("Address:", _txtRegAddress, ref y);
            AddRegField("Username *:", _txtRegUser, ref y);
            AddRegField("Password *:", _txtRegPass, ref y, true);

            var btnRegister = new Button
            {
                Text = "Register & Sign In",
                BackColor = Color.FromArgb(5, 150, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Location = new Point(12, y + 12),
                Size = new Size(212, 42),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            var btnBack = new Button
            {
                Text = "Back to Login",
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Location = new Point(235, y + 12),
                Size = new Size(212, 42),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) =>
            {
                _pnlRegisterView.Visible = false;
                _pnlLoginView.Visible = true;
            };

            _pnlRegisterView.Controls.Add(lblTitle);
            _pnlRegisterView.Controls.Add(btnRegister);
            _pnlRegisterView.Controls.Add(btnBack);
        }

        private void AddRegField(string label, TextBox txt, ref int y, bool isPass = false)
        {
            var lbl = new Label { Text = label, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Location = new Point(12, y + 4), Width = 135 };
            txt.Font = new Font("Segoe UI", 10f);
            txt.Location = new Point(150, y);
            txt.Width = 297;
            if (isPass) txt.UseSystemPasswordChar = true;
            _pnlRegisterView.Controls.Add(lbl);
            _pnlRegisterView.Controls.Add(txt);
            y += 46;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = _txtUsername.Text.Trim();
            string password = _txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Session.Clear();

                if (_rbStaff.Checked)
                {
                    User? user = _userRepo.LoginStaff(username, password);
                    if (user == null)
                    {
                        MessageBox.Show("Invalid staff username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    Session.CurrentUser = user;
                }
                else
                {
                    Owner? owner = _userRepo.LoginCustomer(username, password);
                    if (owner == null)
                    {
                        MessageBox.Show("Invalid customer username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    Session.CurrentOwner = owner;
                }

                Form1 mainForm = new Form1();
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtRegName.Text) ||
                string.IsNullOrWhiteSpace(_txtRegPhone.Text) ||
                string.IsNullOrWhiteSpace(_txtRegUser.Text) ||
                string.IsNullOrWhiteSpace(_txtRegPass.Text))
            {
                MessageBox.Show("Full Name, Phone, Username, and Password are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string username = _txtRegUser.Text.Trim();
                if (_userRepo.IsCustomerUsernameTaken(username))
                {
                    MessageBox.Show("This username is already taken. Please choose another one.", "Username Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Session.Clear();
                Session.CurrentOwner = _userRepo.RegisterCustomer(
                    _txtRegName.Text.Trim(),
                    _txtRegPhone.Text.Trim(),
                    _txtRegEmail.Text.Trim(),
                    _txtRegAddress.Text.Trim(),
                    username,
                    _txtRegPass.Text.Trim()
                );

                MessageBox.Show("Account created successfully! Welcome to VetLife.", "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form1 mainForm = new Form1();
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}