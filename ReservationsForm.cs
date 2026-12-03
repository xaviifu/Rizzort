using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Rizzort.Data;
using Rizzort.Helpers;
using Rizzort.Models;
using Rizzort.Services;

namespace Rizzort
{
    // "My Reservations": list, search, view receipt, edit and delete saved bookings.
    public class ReservationsForm : Form
    {
        private readonly BookingRepository repository = new BookingRepository();
        private readonly BookingService service = new BookingService();

        private TextBox txtSearch;
        private ComboBox cmbWhen;
        private Button btnClear;
        private DataGridView grid;
        private Button btnView;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClose;
        private Label lblSummary;

        public ReservationsForm()
        {
            BuildUi();

            txtSearch.TextChanged += (s, e) => LoadData();
            cmbWhen.SelectedIndexChanged += (s, e) => LoadData();
            Load += (s, e) => LoadData();
        }

        private Booking SelectedBooking
        {
            get
            {
                return grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].Tag as Booking : null;
            }
        }

        // ---------- Screen layout ----------

        private void BuildUi()
        {
            Text = "My Reservations";
            ClientSize = new Size(1100, 620);
            MinimumSize = new Size(900, 480);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Page;
            Font = new Font("Segoe UI", 9.5F);

            // Title bar
            var header = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Theme.Deep };
            header.Controls.Add(new Label
            {
                Text = "My Reservations",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 10)
            });
            header.Controls.Add(new Label
            {
                Text = "Search, view, edit or delete saved bookings.",
                ForeColor = Color.FromArgb(190, 215, 230),
                AutoSize = true,
                Location = new Point(26, 44)
            });

            // Search bar
            var filterBar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White };
            txtSearch = new TextBox
            {
                PlaceholderText = "Search name, reference, email, mobile, package or cottage",
                Location = new Point(24, 16),
                Width = 430
            };
            cmbWhen = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(468, 16),
                Width = 140
            };
            cmbWhen.Items.AddRange(new object[] { "All", "Upcoming", "Past" });
            cmbWhen.SelectedIndex = 0;
            btnClear = MakeButton("Clear", 620, 13, 80, 30, Color.White, Theme.Deep);
            btnClear.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbWhen.SelectedIndex = 0;
                LoadData();
            };
            filterBar.Controls.AddRange(new Control[] { txtSearch, cmbWhen, btnClear });

            // Table
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Theme.Line,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38
            };
            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Deep;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Deep;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 238, 245);
            grid.DefaultCellStyle.SelectionForeColor = Theme.Deep;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 250, 253);

            AddColumn("Reference", 120);
            AddColumn("Guest", 115);
            AddColumn("Package", 80);
            AddColumn("Cottage", 105);
            AddColumn("Visit date", 90);
            AddColumn("Guests", 50);
            AddColumn("Total", 80);
            AddColumn("Payment", 65);
            AddColumn("Booked by", 80);
            grid.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            grid.SelectionChanged += (s, e) => UpdateButtons();
            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) ViewReceipt();
            };

            // Buttons
            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White };
            btnView = MakeButton("View receipt", 24, 14, 130, 36, Theme.Teal, Color.White);
            btnEdit = MakeButton("Edit", 164, 14, 100, 36, Theme.Deep, Color.White);
            btnDelete = MakeButton("Delete", 274, 14, 100, 36, Theme.Danger, Color.White);
            btnClose = MakeButton("Close", 960, 14, 110, 36, Color.White, Theme.Deep);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnView.Click += (s, e) => ViewReceipt();
            btnEdit.Click += (s, e) => EditSelected();
            btnDelete.Click += (s, e) => DeleteSelected();
            btnClose.Click += (s, e) => Close();

            lblSummary = new Label
            {
                AutoSize = false,
                Location = new Point(390, 14),
                Size = new Size(550, 36),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Theme.Deep,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            bottomBar.Controls.AddRange(new Control[] { btnView, btnEdit, btnDelete, lblSummary, btnClose });

            // The control added first is docked last, so the table fills what is left.
            Controls.Add(grid);
            Controls.Add(bottomBar);
            Controls.Add(filterBar);
            Controls.Add(header);
        }

        private void AddColumn(string title, float weight)
        {
            int index = grid.Columns.Add("col" + grid.Columns.Count, title);
            grid.Columns[index].FillWeight = weight;
        }

        private static Button MakeButton(string text, int x, int y, int width, int height, Color back, Color fore)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = back == Color.White ? Theme.Line : back;
            return button;
        }

        // ---------- Loading and actions ----------

        private void LoadData()
        {
            IList<Booking> list;
            try
            {
                list = repository.Search(txtSearch.Text, (string)cmbWhen.SelectedItem);
            }
            catch (Exception ex)
            {
                ShowError(ex);
                return;
            }

            Booking previous = SelectedBooking;

            grid.Rows.Clear();
            foreach (Booking booking in list)
            {
                int row = grid.Rows.Add(booking.Reference, booking.GuestName, booking.Package.Name,
                    booking.Cottage.Name, booking.VisitDateText, booking.Guests,
                    Money.Peso(booking.Total), booking.PaymentMethod, booking.CreatedBy);
                grid.Rows[row].Tag = booking;

                // Keep the same reservation selected after a refresh.
                if (previous != null && booking.Id == previous.Id)
                    grid.CurrentCell = grid.Rows[row].Cells[0];
            }

            // Select the first row when nothing was selected before.
            if (grid.Rows.Count > 0 && grid.SelectedRows.Count == 0)
                grid.CurrentCell = grid.Rows[0].Cells[0];

            lblSummary.Text = list.Count == 0
                ? "No reservations found."
                : list.Count + (list.Count == 1 ? " reservation" : " reservations") +
                  "   •   Total " + Money.Peso(list.Sum(b => b.Total));

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasSelection = SelectedBooking != null;
            btnView.Enabled = hasSelection;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        private void ViewReceipt()
        {
            Booking booking = SelectedBooking;
            if (booking == null) return;

            using (var receipt = new ReceiptForm(booking, false))
                receipt.ShowDialog(this);
        }

        private void EditSelected()
        {
            Booking booking = SelectedBooking;
            if (booking == null) return;

            using (var dialog = new EditBookingForm(booking))
                dialog.ShowDialog(this);

            // Reload either way so the table always matches the database.
            LoadData();
        }

        private void DeleteSelected()
        {
            Booking booking = SelectedBooking;
            if (booking == null) return;

            DialogResult answer = MessageBox.Show(this,
                "Delete reservation " + booking.Reference + " for " + booking.GuestName + "?\nThis cannot be undone.",
                "Delete reservation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            try
            {
                service.Delete(booking.Id);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            LoadData();
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(this, ex.Message, "My Reservations", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
