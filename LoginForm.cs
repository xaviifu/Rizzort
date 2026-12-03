using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Rizzort.Data;
using Rizzort.Models;

namespace Rizzort
{
    public partial class LoginForm : Form
    {
        // Accounts are stored in the database (passwords are hashed).
        private readonly UserRepository userRepository = new UserRepository();

        // "Remember me" saves the username only, never the password.
        private static readonly string RememberFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RizzortLogin", "user.txt");

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Round the help button.
            using (var circle = new GraphicsPath())
            {
                circle.AddEllipse(0, 0, btnHelp.Width, btnHelp.Height);
                btnHelp.Region = new Region(circle);
            }
            using (var path = RoundedRect(new RectangleF(0, 0, btnSignIn.Width, btnSignIn.Height), 7))
                btnSignIn.Region = new Region(path);

            btnShowPassword.Text = "";   // the eye icon is drawn instead
            LoadRememberedUser();
            ActiveControl = txtUsername.Text.Length == 0 ? txtUsername : txtPassword;
        }

        // ---------- Custom drawing ----------

        private void InputPanel_Paint(object sender, PaintEventArgs e)
        {
            var panel = (Panel)sender;
            bool focused = panel.ContainsFocus;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedRect(new RectangleF(1, 1, panel.Width - 3, panel.Height - 3), 7))
            using (var pen = new Pen(focused ? Color.FromArgb(31, 154, 160) : Color.FromArgb(214, 221, 226)))
                e.Graphics.DrawPath(pen, path);
        }

        private void InputPanel_Click(object sender, EventArgs e)
        {
            (sender == pnlUsername ? txtUsername : txtPassword).Focus();
        }

        private void Input_FocusChanged(object sender, EventArgs e)
        {
            ((Control)sender).Parent.Invalidate();
        }

        private void btnSignIn_Paint(object sender, PaintEventArgs e)
        {
            Rectangle area = btnSignIn.ClientRectangle;
            using (var brush = new LinearGradientBrush(area, Color.FromArgb(34, 167, 161),
                                                       Color.FromArgb(38, 140, 162), 0f))
                e.Graphics.FillRectangle(brush, area);
            TextRenderer.DrawText(e.Graphics, btnSignIn.Text, btnSignIn.Font, area, Color.White,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void btnShowPassword_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Color.FromArgb(125, 136, 145), 1.4f))
            {
                g.DrawBezier(pen, 8, 15, 12, 8, 20, 8, 24, 15);
                g.DrawBezier(pen, 8, 15, 12, 22, 20, 22, 24, 15);
                g.DrawEllipse(pen, 13, 12, 6, 6);
                if (!txtPassword.UseSystemPasswordChar) g.DrawLine(pen, 9, 22, 23, 8);
            }
        }

        private static GraphicsPath RoundedRect(RectangleF r, float radius)
        {
            float d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ---------- Button actions ----------

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnShowPassword.Invalidate();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var form = new RegisterForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;

                txtUsername.Text = form.CreatedUsername;
                txtPassword.Clear();
                lblMessage.Text = "Account created. Please sign in.";
                lblMessage.ForeColor = Color.FromArgb(31, 154, 160);
                txtPassword.Focus();
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            Info("Enter your username and password, then click \"Sign in to dashboard\".", "Help");
        }

        private void ShowError(string text)
        {
            lblMessage.Text = text ?? "Need help? Contact your system administrator.";
            lblMessage.ForeColor = text == null ? Color.FromArgb(125, 136, 145) : Color.FromArgb(200, 55, 55);
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0)
            {
                ShowError("Please enter your username.");
                txtUsername.Focus();
                return;
            }
            if (password.Length == 0)
            {
                ShowError("Please enter your password.");
                txtPassword.Focus();
                return;
            }

            User user;
            try
            {
                user = userRepository.Authenticate(username, password);
            }
            catch (Exception ex)
            {
                ShowError("Database error: " + ex.Message);
                return;
            }

            if (user == null)
            {
                ShowError("Incorrect username or password.");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            ShowError(null);
            SaveRememberedUser(user.Username);
            OpenHome(user);
        }

        // Opens the booking screen. Closing it exits the app, unless the user signed out.
        private void OpenHome(User user)
        {
            var home = new HomeForm(user);
            home.FormClosed += (s, e) =>
            {
                if (home.LoggedOut)
                {
                    txtPassword.Clear();
                    ShowError(null);
                    Show();
                    ActiveControl = txtPassword;
                }
                else
                {
                    Close();
                }
            };

            Hide();
            home.Show();
        }

        private void LoadRememberedUser()
        {
            try
            {
                if (!File.Exists(RememberFile)) return;
                txtUsername.Text = File.ReadAllText(RememberFile);
                chkRemember.Checked = true;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private void SaveRememberedUser(string user)
        {
            try
            {
                if (chkRemember.Checked)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(RememberFile));
                    File.WriteAllText(RememberFile, user);
                }
                else
                {
                    File.Delete(RememberFile);
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private void Info(string text, string title)
        {
            MessageBox.Show(this, text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    }
}
