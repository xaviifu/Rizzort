using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using Rizzort.Data;
using Rizzort.Helpers;
using Rizzort.Models;
using Rizzort.Services;

namespace Rizzort
{
    public partial class HomeForm : Form
    {
        // Prices, hours and capacities live in ResortCatalog (edit them there).
        private readonly IReadOnlyList<Package> packages = ResortCatalog.Packages;
        private readonly IReadOnlyList<Cottage> cottages = ResortCatalog.Cottages;

        private readonly BookingService bookingService = new BookingService();
        private readonly BookingRepository bookingRepository = new BookingRepository();
        private readonly User currentUser;

        private static readonly Color Teal = Color.FromArgb(42, 170, 196);
        private static readonly Color Deep = Color.FromArgb(19, 76, 112);
        private static readonly Color Gold = Color.FromArgb(240, 184, 72);
        private static readonly Color Line = Color.FromArgb(214, 226, 236);

        private int package = 0;
        private int cottage = 3;
        private int guests = 3;
        private readonly DateTime initialDate;

        // True when the user chose to sign out (the login screen comes back).
        public bool LoggedOut { get; private set; }

        private readonly Panel[] packageCards;
        private readonly PictureBox[] packagePictures;
        private readonly Button[] packageButtons;
        private readonly Panel[] cottageCards;
        private readonly Button[] cottageButtons;

        // Used by the Visual Studio Designer.
        public HomeForm() : this(null)
        {
        }

        public HomeForm(User user)
        {
            InitializeComponent();
            currentUser = user;

            // A visit cannot be booked in the past.
            dtpDate.Value = DateTime.Today;
            dtpDate.MinDate = DateTime.Today;
            initialDate = dtpDate.Value;

            packageCards = new[] { pnlPackage0, pnlPackage1, pnlPackage2 };
            packagePictures = new[] { picPackage0, picPackage1, picPackage2 };
            packageButtons = new[] { btnPackage0, btnPackage1, btnPackage2 };
            cottageCards = new[] { pnlCottage0, pnlCottage1, pnlCottage2, pnlCottage3, pnlCottage4 };
            cottageButtons = new[] { btnCottage0, btnCottage1, btnCottage2, btnCottage3, btnCottage4 };

            EnableDoubleBuffer(this);
            ApplyStyles();
            ApplyProfile();
            UpdateSummary();
        }

        // Reduces flicker while scrolling.
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                if (!DesignMode) cp.ExStyle |= 0x02000000;   // WS_EX_COMPOSITED
                return cp;
            }
        }

        private static void EnableDoubleBuffer(Control parent)
        {
            PropertyInfo property = typeof(Control).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            property.SetValue(parent, true, null);
            foreach (Control child in parent.Controls) EnableDoubleBuffer(child);
        }

        // ---------- Rounded corners and custom drawing ----------

        private void ApplyStyles()
        {
            // Cards
            foreach (Panel card in packageCards)
            {
                Panel c = card;
                Round(c, 12);
                // The border goes around the whole card, including over the photo.
                c.Paint += (s, e) => DrawCardBorder(e.Graphics, c, new Point(0, 0));
            }
            foreach (PictureBox picture in packagePictures)
            {
                PictureBox p = picture;
                p.Paint += (s, e) => DrawCardBorder(e.Graphics, (Panel)p.Parent, p.Location);
            }
            foreach (Panel card in cottageCards)
            {
                Panel c = card;
                Round(c, 10);
                foreach (Control child in c.Controls)
                {
                    if (!(child is PictureBox)) continue;
                    Control p = child;
                    p.Paint += (s, e) =>
                    {
                        if (Array.IndexOf(cottageCards, c) != cottage) return;
                        e.Graphics.TranslateTransform(-p.Left, -p.Top);
                        DrawBorder(e.Graphics, c, Teal, 2f, 10);
                    };
                }
                c.Paint += (s, e) => DrawBorder(e.Graphics, c,
                    Array.IndexOf(cottageCards, c) == cottage ? Teal : Line,
                    Array.IndexOf(cottageCards, c) == cottage ? 2f : 1f, 10);
            }

            Round(pnlDate, 12);
            pnlDate.Paint += (s, e) => DrawBorder(e.Graphics, pnlDate, Line, 1f, 12);
            Round(pnlSummary, 18);
            pnlSummary.Paint += (s, e) => DrawBorder(e.Graphics, pnlSummary, Teal, 1.5f, 18);
            Round(pnlStepper, 41);

            // Round shapes on solid backgrounds (smooth edges)
            Control[] circles = { lblStep1, lblStep2, lblStep3, lblStep4, lblStep5, lblAvatar, lblDateIcon };
            foreach (Control circle in circles) SmoothLabel(circle, circle.Width / 2f);
            SmoothLabel(lblDateStatus, 10);

            // Shapes on top of pictures
            Round(lblWelcome, 11);
            Round(lblPopular, 9);
            Round(lblCheck, 11);
            foreach (Panel card in cottageCards)
                foreach (Control c in card.Controls)
                    if (c.Name.StartsWith("lblAvail")) Round(c, 7);
            Round(pnlProfile, 20);

            // Buttons
            Button[] pills = { btnHome, btnPackages, btnCottages, btnReservations, btnContact,
                               btnBell, btnPackage0, btnPackage1, btnPackage2,
                               btnCash, btnCard };
            foreach (Button button in pills) SmoothButton(button, null);
            foreach (Button button in cottageButtons) SmoothButton(button, Deep);
            SmoothButton(btnMinus, Line);
            SmoothButton(btnPlus, Line);

            Round(btnBook, 19);
            btnBook.FlatAppearance.BorderColor = Teal;
            btnBook.Paint += (s, e) => DrawBorder(e.Graphics, btnBook, Teal, 1.5f, 19);
            Round(btnHelp, 18);

            // Step 04: guest details
            Round(pnlPayment, 14);
            pnlPayment.Paint += (s, e) => DrawBorder(e.Graphics, pnlPayment, Line, 1f, 14);
            Round(pnlGuest, 14);
            pnlGuest.Paint += (s, e) => DrawBorder(e.Graphics, pnlGuest, Line, 1f, 14);
            StyleInput(pnlFullName, txtFullName);
            StyleInput(pnlEmail, txtEmail);
            StyleInput(pnlMobile, txtMobile);
        }

        // Rounded border: teal when focused, red when the entry is invalid (Tag = "error").
        private static void StyleInput(Panel panel, TextBox input)
        {
            Round(panel, 8);
            panel.Paint += (s, e) =>
            {
                Color color = (input.Tag as string) == "error" ? Color.FromArgb(200, 55, 55)
                            : input.Focused ? Teal : Line;
                DrawBorder(e.Graphics, panel, color, 1.3f, 8);
            };
            panel.Click += (s, e) => input.Focus();
            input.Enter += (s, e) => panel.Invalidate();
            input.Leave += (s, e) => panel.Invalidate();
            input.TextChanged += (s, e) => { input.Tag = null; panel.Invalidate(); };
        }

        private static GraphicsPath RoundedRect(RectangleF r, float radius)
        {
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void Round(Control control, float radius)
        {
            using (var path = RoundedRect(new RectangleF(0, 0, control.Width, control.Height), radius))
                control.Region = new Region(path);
        }

        private static void DrawBorder(Graphics g, Control c, Color color, float width, float radius)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var area = new RectangleF(width / 2, width / 2, c.Width - width - 0.5f, c.Height - width - 0.5f);
            using (var path = RoundedRect(area, radius))
            using (var pen = new Pen(color, width))
                g.DrawPath(pen, path);
        }

        private void DrawCardBorder(Graphics g, Panel card, Point offset)
        {
            bool selected = Array.IndexOf(packageCards, card) == package;
            GraphicsState state = g.Save();
            g.TranslateTransform(-offset.X, -offset.Y);
            DrawBorder(g, card, selected ? Gold : Line, selected ? 2.5f : 1f, 12);
            g.Restore(state);
        }

        private static void SmoothLabel(Control label, float radius)
        {
            label.Paint += (s, e) =>
            {
                e.Graphics.Clear(label.Parent.BackColor);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(new RectangleF(0, 0, label.Width - 1, label.Height - 1), radius))
                using (var brush = new SolidBrush(label.BackColor))
                    e.Graphics.FillPath(brush, path);
                DrawCentered(e.Graphics, label);
            };
        }

        private static void SmoothButton(Button button, Color? border)
        {
            button.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.Clear(button.Parent.BackColor);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                var area = new RectangleF(0.5f, 0.5f, button.Width - 2, button.Height - 2);
                using (var path = RoundedRect(area, button.Height / 2f))
                {
                    bool gradient = border == null && button.BackColor != button.Parent.BackColor;
                    Color end = gradient ? ControlPaint.Dark(button.BackColor, 0.05f) : button.BackColor;
                    using (var brush = new LinearGradientBrush(button.ClientRectangle, button.BackColor, end, 0f))
                        g.FillPath(brush, path);

                    if (border != null)
                        using (var pen = new Pen(border.Value))
                            g.DrawPath(pen, path);
                }
                DrawCentered(g, button);
            };
        }

        private static void DrawCentered(Graphics g, Control c)
        {
            TextRenderer.DrawText(g, c.Text, c.Font, c.ClientRectangle, c.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding);
        }

        // ---------- Booking logic ----------

        private void UpdateSummary()
        {
            Package selectedPackage = packages[package];
            Cottage selectedCottage = cottages[cottage];

            int capacity = selectedCottage.Capacity;
            guests = Math.Max(1, Math.Min(guests, capacity));

            lblSelPackage.Text = selectedPackage.Name;
            picThumb.Image = packagePictures[package].Image;
            picThumb.SizeMode = PictureBoxSizeMode.StretchImage;
            lblHours.Text = selectedPackage.Hours;

            lblDateValue.Text = dtpDate.Value.ToString("MMM d, yyyy", CultureInfo.InvariantCulture);
            lblCottageValue.Text = selectedCottage.Name;
            lblGuests.Text = guests.ToString();
            lblGuestsHint.Text = "Cottage fits " + capacity;
            btnMinus.Enabled = guests > 1;
            btnPlus.Enabled = guests < capacity;

            lblPackageLineKey.Text = selectedPackage.Name + " × " + guests;
            lblPackageLineValue.Text = Money.Peso(selectedPackage.ComputeCost(guests));
            lblCottageLineKey.Text = selectedCottage.Name;
            lblCottageLineValue.Text = Money.Peso(selectedCottage.ComputeCost(guests));
            lblTotal.Text = Money.Peso(BookingService.CalculateTotal(selectedPackage, selectedCottage, guests));

            for (int i = 0; i < packageButtons.Length; i++)
            {
                packageButtons[i].Text = (i == package ? "Selected" : "Select") + "  →";
                packageButtons[i].BackColor = i == package ? Teal : Deep;
                packageButtons[i].Invalidate();
                packageCards[i].Invalidate(true);
            }

            for (int i = 0; i < cottageButtons.Length; i++)
            {
                cottageButtons[i].Text = i == cottage ? "Selected" : "Select";
                cottageButtons[i].Invalidate();
                cottageCards[i].Invalidate(true);
            }

            // Move the check mark to the selected cottage.
            lblCheck.Parent = cottageCards[cottage];
            lblCheck.BringToFront();
        }

        // Shows the signed-in user in the header. Clicking it offers to sign out.
        private void ApplyProfile()
        {
            if (currentUser == null) return;

            lblAvatar.Text = currentUser.Initials;
            lblUserName.Text = currentUser.FullName;
            lblUserRole.Text = currentUser.Role;

            foreach (Control part in new Control[] { pnlProfile, lblAvatar, lblUserName, lblUserRole })
            {
                part.Cursor = Cursors.Hand;
                part.Click += Profile_Click;
            }
        }

        private void Profile_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(this, "Do you want to sign out of Rizzort?", "Sign out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            LoggedOut = true;
            Close();
        }

        // ---------- Events ----------

        private void btnPackage_Click(object sender, EventArgs e)
        {
            package = int.Parse((string)((Control)sender).Tag);
            UpdateSummary();
        }

        private void btnCottage_Click(object sender, EventArgs e)
        {
            cottage = int.Parse((string)((Control)sender).Tag);
            UpdateSummary();
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            guests--;
            UpdateSummary();
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            guests++;
            UpdateSummary();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            // This can fire while the form is still being built.
            if (packageCards != null) UpdateSummary();
        }

        private void ScrollToY(int y)
        {
            pnlScroll.AutoScrollPosition = new Point(0, y);
        }

        private void btnBook_Click(object sender, EventArgs e) { ScrollToY(375); }

        private void lnkChange_Click(object sender, EventArgs e) { ScrollToY(375); }

        private void Nav_Click(object sender, EventArgs e)
        {
            // Highlight the clicked menu item.
            foreach (Button item in new[] { btnHome, btnPackages, btnCottages, btnReservations, btnContact })
            {
                item.BackColor = item == sender ? Teal : pnlHeader.BackColor;
                item.Invalidate();
            }

            if (sender == btnHome) ScrollToY(0);
            else if (sender == btnPackages) ScrollToY(375);
            else if (sender == btnCottages) ScrollToY(740);
            else if (sender == btnContact) Info("Rizzort Pool Resort\nMaysan, Valenzuela", "Contact Us");
            else if (sender == btnReservations) OpenReservations();
        }

        // Tells the user how many visits are coming up in the next 7 days.
        private void btnBell_Click(object sender, EventArgs e)
        {
            try
            {
                int upcoming = bookingRepository.CountUpcoming(7);
                Info(upcoming == 0
                        ? "There are no reservations in the next 7 days."
                        : "There " + (upcoming == 1 ? "is 1 reservation" : "are " + upcoming + " reservations") +
                          " in the next 7 days.\nOpen \"My Reservations\" to see the details.",
                     "Notifications");
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void OpenReservations()
        {
            using (var form = new ReservationsForm())
                form.ShowDialog(this);
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            Info("Pick a package, date, cottage and number of guests, enter your details, then choose Cash or Card.", "Help");
        }

        // ---------- Guest details checks ----------

        private bool Check(TextBox input, bool valid, string message)
        {
            if (valid) return true;

            input.Tag = "error";
            input.Parent.Invalidate();
            ScrollToY(pnlGuest.Top - 200);
            Info(message, "Guest details");
            input.Focus();
            return false;
        }

        private bool ValidateGuest()
        {
            return Check(txtFullName, txtFullName.Text.Trim().Length > 0, "Please enter your full name.")
                && Check(txtEmail, InputValidator.IsValidEmail(txtEmail.Text), "Please enter a valid email address.")
                && Check(txtMobile, InputValidator.IsValidMobile(txtMobile.Text),
                         "Please enter a valid mobile number, e.g. +63 912 345 6789.");
        }

        private void btnCash_Click(object sender, EventArgs e) { ShowReceipt("Cash"); }

        private void btnCard_Click(object sender, EventArgs e) { ShowReceipt("Card"); }

        private void ShowReceipt(string paymentMethod)
        {
            if (!ValidateGuest()) return;

            Booking booking;
            try
            {
                // The service checks the rules and saves the booking to the database.
                booking = bookingService.Create(
                    txtFullName.Text.Trim(), txtEmail.Text.Trim(), txtMobile.Text.Trim(),
                    packages[package], cottages[cottage], guests, dtpDate.Value.Date,
                    paymentMethod, currentUser == null ? null : currentUser.Username);
            }
            catch (ArgumentException ex)
            {
                Warn(ex.Message, "Booking");
                return;
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
                return;
            }

            // The booking is already saved, so the form is cleared however the receipt is closed.
            // This prevents saving the same booking twice.
            using (var receipt = new ReceiptForm(booking, true))
                receipt.ShowDialog(this);
            ResetBooking();
        }

        // Puts everything back to the starting values.
        private void ResetBooking()
        {
            package = 0;
            cottage = 3;
            guests = 3;
            dtpDate.Value = initialDate;
            txtFullName.Clear();
            txtEmail.Clear();
            txtMobile.Clear();
            UpdateSummary();

            // Focus a top control first so the page does not jump back down.
            btnHome.Focus();
            Nav_Click(btnHome, EventArgs.Empty);
        }

        private void Info(string text, string title)
        {
            MessageBox.Show(this, text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Warn(string text, string title)
        {
            MessageBox.Show(this, text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowDbError(Exception ex)
        {
            MessageBox.Show(this, "Something went wrong while using the database.\n\n" + ex.Message,
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {

        }
    }
}
