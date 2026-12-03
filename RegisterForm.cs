using System;
using System.Drawing;
using System.Windows.Forms;
using Rizzort.Data;
using Rizzort.Helpers;
using Rizzort.Models;

namespace Rizzort
{
    // Creates a new staff account in the database.
    // A preview card shows the account as it is being typed.
    public class RegisterForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        private Panel pnlPreview;
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirm;
        private CheckBox chkShowPassword;
        private Label lblMessage;
        private Button btnCreate;
        private Button btnCancel;

        // The username of the account that was just created.
        public string CreatedUsername { get; private set; }

        public RegisterForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Create account";
            ClientSize = new Size(400, 545);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);

            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Deep };
            header.Controls.Add(new Label
            {
                Text = "Create account",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 8)
            });
            header.Controls.Add(new Label
            {
                Text = "For Rizzort resort staff",
                ForeColor = Color.FromArgb(190, 215, 230),
                AutoSize = true,
                Location = new Point(26, 38)
            });
            Controls.Add(header);

            // Preview of the account being created.
            pnlPreview = new Panel
            {
                Location = new Point(30, 80),
                Size = new Size(340, 72),
                BackColor = Theme.Page
            };
            pnlPreview.Paint += pnlPreview_Paint;
            Controls.Add(pnlPreview);

            txtFullName = new TextBox { Width = 340, MaxLength = 100 };
            txtUsername = new TextBox { Width = 340, MaxLength = 20 };
            txtPassword = new TextBox { Width = 340, UseSystemPasswordChar = true };
            txtConfirm = new TextBox { Width = 340, UseSystemPasswordChar = true };

            // The preview updates while the person types.
            txtFullName.TextChanged += (s, e) => pnlPreview.Invalidate();
            txtUsername.TextChanged += (s, e) => pnlPreview.Invalidate();

            int y = 170;
            AddField("Full name", txtFullName, ref y);
            AddField("Username (3–20 letters, numbers, . _ -)", txtUsername, ref y);
            AddField("Password (at least 6 characters)", txtPassword, ref y);
            AddField("Confirm password", txtConfirm, ref y);

            chkShowPassword = new CheckBox
            {
                Text = "Show password",
                AutoSize = true,
                ForeColor = Theme.Deep,
                Location = new Point(30, y - 6)
            };
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                bool hide = !chkShowPassword.Checked;
                txtPassword.UseSystemPasswordChar = hide;
                txtConfirm.UseSystemPasswordChar = hide;
            };
            Controls.Add(chkShowPassword);

            lblMessage = new Label
            {
                AutoSize = false,
                Location = new Point(30, y + 22),
                Size = new Size(340, 36),
                ForeColor = Theme.Danger
            };
            Controls.Add(lblMessage);

            btnCreate = new Button
            {
                Text = "Create account",
                Location = new Point(130, 490),
                Size = new Size(140, 38),
                BackColor = Theme.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnCreate.FlatAppearance.BorderColor = Theme.Teal;
            btnCreate.Click += btnCreate_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(280, 490),
                Size = new Size(90, 38),
                BackColor = Color.White,
                ForeColor = Theme.Deep,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderColor = Theme.Line;

            Controls.Add(btnCreate);
            Controls.Add(btnCancel);
            AcceptButton = btnCreate;
            CancelButton = btnCancel;
        }

        private void AddField(string caption, TextBox box, ref int y)
        {
            Controls.Add(new Label
            {
                Text = caption,
                AutoSize = true,
                ForeColor = Theme.Deep,
                Location = new Point(30, y)
            });
            box.Location = new Point(30, y + 22);
            Controls.Add(box);
            y += 62;
        }

        // Draws the account card: initials circle, full name, username and role.
        private void pnlPreview_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            string name = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            bool hasName = name.Length > 0;
            bool hasUsername = username.Length > 0;

            string initials = hasName ? new User(0, "preview", name, "Staff").Initials : "?";
            Color grey = Color.FromArgb(125, 136, 145);

            using (var border = new Pen(Theme.Line))
                g.DrawRectangle(border, 0, 0, pnlPreview.Width - 1, pnlPreview.Height - 1);

            using (var brush = new SolidBrush(Theme.Teal))
                g.FillEllipse(brush, 14, 13, 46, 46);

            using (var avatarFont = new Font("Segoe UI", 13F, FontStyle.Bold))
            using (var nameFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (var smallFont = new Font("Segoe UI", 9F))
            {
                TextRenderer.DrawText(g, initials, avatarFont, new Rectangle(14, 13, 46, 46), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, hasName ? name : "Your full name", nameFont, new Point(72, 13),
                    hasName ? Theme.Deep : grey);
                TextRenderer.DrawText(g, (hasUsername ? "@" + username : "@username") + "   •   Staff account",
                    smallFont, new Point(72, 38), hasUsername ? Theme.Teal : grey);
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (fullName.Length == 0)
            {
                lblMessage.Text = "Please enter your full name.";
                txtFullName.Focus();
            }
            else if (!InputValidator.IsValidUsername(username))
            {
                lblMessage.Text = "Username must be 3–20 characters: letters, numbers, dot, dash or underscore.";
                txtUsername.Focus();
            }
            else if (!InputValidator.IsValidPassword(password))
            {
                lblMessage.Text = "Password must be at least 6 characters.";
                txtPassword.Focus();
            }
            else if (password != txtConfirm.Text)
            {
                lblMessage.Text = "The two passwords do not match.";
                txtConfirm.Clear();
                txtConfirm.Focus();
            }
            else
            {
                try
                {
                    userRepository.Register(username, fullName, password);
                    CreatedUsername = username;
                    DialogResult = DialogResult.OK;
                }
                catch (InvalidOperationException ex)
                {
                    lblMessage.Text = ex.Message;
                    txtUsername.Focus();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Database error: " + ex.Message;
                }
            }
        }
    }
}
