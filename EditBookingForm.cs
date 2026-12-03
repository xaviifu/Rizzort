using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Rizzort.Helpers;
using Rizzort.Models;
using Rizzort.Services;

namespace Rizzort
{
    // Lets staff change the details of a saved reservation.
    public class EditBookingForm : Form
    {
        private readonly Booking booking;
        private readonly BookingService service = new BookingService();

        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtMobile;
        private ComboBox cmbPackage;
        private DateTimePicker dtpDate;
        private ComboBox cmbCottage;
        private NumericUpDown nudGuests;
        private Label lblHint;
        private ComboBox cmbPayment;
        private Label lblTotal;
        private Button btnSave;
        private Button btnCancel;

        public EditBookingForm(Booking booking)
        {
            if (booking == null) throw new ArgumentNullException(nameof(booking));
            this.booking = booking;

            BuildUi();
            LoadValues();
        }

        private void BuildUi()
        {
            Text = "Edit reservation";
            ClientSize = new Size(470, 545);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);

            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Deep };
            header.Controls.Add(new Label
            {
                Text = "Edit reservation",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 8)
            });
            header.Controls.Add(new Label
            {
                Text = booking.Reference,
                ForeColor = Color.FromArgb(190, 215, 230),
                AutoSize = true,
                Location = new Point(26, 38)
            });
            Controls.Add(header);

            txtName = new TextBox { Width = 270 };
            txtEmail = new TextBox { Width = 270 };
            txtMobile = new TextBox { Width = 270 };

            cmbPackage = new ComboBox { Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPackage.Items.AddRange(ResortCatalog.Packages.ToArray());

            dtpDate = new DateTimePicker { Width = 270, Format = DateTimePickerFormat.Custom, CustomFormat = "MMM d, yyyy" };

            cmbCottage = new ComboBox { Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCottage.Items.AddRange(ResortCatalog.Cottages.ToArray());

            nudGuests = new NumericUpDown { Width = 90, Minimum = 1, Maximum = 20, Value = 1 };
            lblHint = new Label { AutoSize = true, ForeColor = Color.FromArgb(125, 136, 145) };

            cmbPayment = new ComboBox { Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPayment.Items.AddRange(new object[] { "Cash", "Card" });

            lblTotal = new Label
            {
                AutoSize = true,
                ForeColor = Theme.Deep,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };

            int y = 82;
            AddRow("Guest name", txtName, ref y);
            AddRow("Email", txtEmail, ref y);
            AddRow("Mobile", txtMobile, ref y);
            AddRow("Package", cmbPackage, ref y);
            AddRow("Visit date", dtpDate, ref y);
            AddRow("Cottage", cmbCottage, ref y);
            AddRow("Guests", nudGuests, ref y);
            lblHint.Location = new Point(262, y - 41);
            Controls.Add(lblHint);
            AddRow("Payment", cmbPayment, ref y);
            AddRow("Total amount", lblTotal, ref y);

            btnSave = new Button
            {
                Text = "Save changes",
                Location = new Point(190, 485),
                Size = new Size(140, 38),
                BackColor = Theme.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderColor = Theme.Teal;
            btnSave.Click += btnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(340, 485),
                Size = new Size(100, 38),
                BackColor = Color.White,
                ForeColor = Theme.Deep,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderColor = Theme.Line;

            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void AddRow(string caption, Control control, ref int y)
        {
            Controls.Add(new Label
            {
                Text = caption,
                AutoSize = true,
                ForeColor = Theme.Deep,
                Location = new Point(28, y + 3)
            });
            control.Location = new Point(160, y);
            Controls.Add(control);
            y += 46;
        }

        private void LoadValues()
        {
            txtName.Text = booking.GuestName;
            txtEmail.Text = booking.Email;
            txtMobile.Text = booking.Mobile;
            cmbPackage.SelectedItem = booking.Package;
            cmbCottage.SelectedItem = booking.Cottage;
            cmbPayment.SelectedItem = booking.PaymentMethod;

            // Old reservations may have a past date, so allow it to stay.
            DateTime saved = booking.VisitDate.Date;
            dtpDate.MinDate = saved < DateTime.Today ? saved : DateTime.Today;
            dtpDate.Value = saved;

            nudGuests.Maximum = booking.Cottage.Capacity;
            nudGuests.Value = Math.Min(booking.Guests, booking.Cottage.Capacity);
            lblHint.Text = "Cottage fits " + booking.Cottage.Capacity;
            UpdateTotal();

            // Hook the events last so loading the values does not trigger them.
            cmbCottage.SelectedIndexChanged += (s, e) => UpdateCapacity();
            cmbPackage.SelectedIndexChanged += (s, e) => UpdateTotal();
            nudGuests.ValueChanged += (s, e) => UpdateTotal();
        }

        private void UpdateCapacity()
        {
            var cottage = (Cottage)cmbCottage.SelectedItem;
            nudGuests.Maximum = cottage.Capacity;   // lowers the value if it no longer fits
            lblHint.Text = "Cottage fits " + cottage.Capacity;
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            var package = cmbPackage.SelectedItem as Package;
            var cottage = cmbCottage.SelectedItem as Cottage;
            if (package == null || cottage == null) return;

            lblTotal.Text = Money.Peso(BookingService.CalculateTotal(package, cottage, (int)nudGuests.Value));
        }

        private void Problem(string message, Control field)
        {
            MessageBox.Show(this, message, "Edit reservation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mobile = txtMobile.Text.Trim();

            if (name.Length == 0) { Problem("Please enter the guest's full name.", txtName); return; }
            if (!InputValidator.IsValidEmail(email)) { Problem("Please enter a valid email address.", txtEmail); return; }
            if (!InputValidator.IsValidMobile(mobile))
            {
                Problem("Please enter a valid mobile number, e.g. +63 912 345 6789.", txtMobile);
                return;
            }

            var package = (Package)cmbPackage.SelectedItem;
            var cottage = (Cottage)cmbCottage.SelectedItem;
            DateTime date = dtpDate.Value.Date;

            try
            {
                if (date != booking.VisitDate.Date) BookingService.ValidateVisitDate(date);

                booking.GuestName = name;
                booking.Email = email;
                booking.Mobile = mobile;
                booking.PaymentMethod = (string)cmbPayment.SelectedItem;
                booking.ChangeStay(package, cottage, (int)nudGuests.Value, date);
                service.Update(booking);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Edit reservation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Edit reservation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
