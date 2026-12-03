using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;
using Rizzort.Helpers;
using Rizzort.Models;

namespace Rizzort
{
    public partial class ReceiptForm : Form
    {
        // Used by the Visual Studio Designer.
        public ReceiptForm()
        {
            InitializeComponent();
            lblCheckIcon.Paint += DrawCheckCircle;
        }

        // allowBookAgain is false when an old receipt is opened from My Reservations.
        public ReceiptForm(Booking booking, bool allowBookAgain) : this()
        {
            lblReference.Text = "Ref. no. " + booking.Reference;
            lblNameValue.Text = booking.GuestName;
            lblEmailValue.Text = booking.Email;
            lblMobileValue.Text = booking.Mobile;
            lblPackageValue.Text = booking.Package.Name;
            lblDateValue.Text = booking.VisitDateText;
            lblHoursValue.Text = booking.Package.Hours;
            lblCottageValue.Text = booking.Cottage.Name;
            lblGuestsValue.Text = booking.Guests.ToString();
            lblPackageFeeValue.Text = Money.Peso(booking.PackageFee);
            lblCottageFeeValue.Text = Money.Peso(booking.CottageFee);
            lblTotalValue.Text = Money.Peso(booking.Total);
            lblPaymentValue.Text = booking.PaymentMethod;
            lblNote.Text = booking.PaymentMethod == "Cash"
                ? "Please pay in cash at the resort front desk."
                : "Please pay by card at the resort front desk.";

            btnBookAgain.Visible = allowBookAgain;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (var document = new PrintDocument())
            using (var dialog = new PrintDialog { Document = document, UseEXDialog = true })
            {
                document.PrintPage += PrintReceipt;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    document.Print();
                }
                catch (InvalidPrinterException ex)
                {
                    MessageBox.Show(this, ex.Message, "Print", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void PrintReceipt(object sender, PrintPageEventArgs e)
        {
            using (var image = new Bitmap(pnlReceipt.Width, pnlReceipt.Height))
            {
                pnlReceipt.DrawToBitmap(image, new Rectangle(Point.Empty, pnlReceipt.Size));
                e.Graphics.DrawImage(image, e.MarginBounds.Left, e.MarginBounds.Top,
                                     image.Width, image.Height);
            }
        }

        // Closes the receipt and tells the home screen to start a new booking.
        private void btnBookAgain_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void DrawCheckCircle(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(pnlReceipt.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(lblCheckIcon.BackColor))
                g.FillEllipse(brush, 0, 0, lblCheckIcon.Width - 1, lblCheckIcon.Height - 1);
            TextRenderer.DrawText(g, lblCheckIcon.Text, lblCheckIcon.Font, lblCheckIcon.ClientRectangle,
                lblCheckIcon.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
