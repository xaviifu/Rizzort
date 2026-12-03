using System;
using System.Globalization;
using Rizzort.Helpers;

namespace Rizzort.Models
{
    // One resort reservation. Data is private and changed only through
    // validated properties and methods (encapsulation).
    public class Booking
    {
        private string guestName;
        private string email;
        private string mobile;
        private string paymentMethod;
        private Package package;
        private Cottage cottage;
        private int guests;
        private DateTime visitDate;
        private decimal packageFee;
        private decimal cottageFee;

        // Used when a guest makes a new booking.
        public Booking(string guestName, string email, string mobile, Package package, Cottage cottage,
                       int guests, DateTime visitDate, string paymentMethod, string createdBy)
        {
            GuestName = guestName;
            Email = email;
            Mobile = mobile;
            PaymentMethod = paymentMethod;
            ChangeStay(package, cottage, guests, visitDate);

            Reference = "RZ-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            CreatedAt = DateTime.Now;
            CreatedBy = string.IsNullOrWhiteSpace(createdBy) ? "guest" : createdBy;
        }

        // Used by the repository to rebuild a saved booking (fees are the saved amounts).
        internal Booking(int id, string reference, string guestName, string email, string mobile,
                         Package package, Cottage cottage, int guests, DateTime visitDate,
                         decimal packageFee, decimal cottageFee, string paymentMethod,
                         DateTime createdAt, string createdBy)
        {
            Id = id;
            Reference = reference;
            this.guestName = guestName;
            this.email = email;
            this.mobile = mobile;
            this.package = package;
            this.cottage = cottage;
            this.guests = guests;
            this.visitDate = visitDate.Date;
            this.packageFee = packageFee;
            this.cottageFee = cottageFee;
            this.paymentMethod = paymentMethod;
            CreatedAt = createdAt;
            CreatedBy = createdBy;
        }

        public int Id { get; internal set; }
        public string Reference { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string CreatedBy { get; private set; }

        public string GuestName
        {
            get { return guestName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Please enter the guest's full name.");
                if (value.Trim().Length > 100)
                    throw new ArgumentException("The guest name is too long (maximum 100 characters).");
                guestName = value.Trim();
            }
        }

        public string Email
        {
            get { return email; }
            set
            {
                if (!InputValidator.IsValidEmail(value))
                    throw new ArgumentException("Please enter a valid email address.");
                if (value.Trim().Length > 150)
                    throw new ArgumentException("The email address is too long (maximum 150 characters).");
                email = value.Trim();
            }
        }

        public string Mobile
        {
            get { return mobile; }
            set
            {
                if (!InputValidator.IsValidMobile(value))
                    throw new ArgumentException("Please enter a valid mobile number, e.g. +63 912 345 6789.");
                mobile = value.Trim();
            }
        }

        public string PaymentMethod
        {
            get { return paymentMethod; }
            set
            {
                if (value != "Cash" && value != "Card")
                    throw new ArgumentException("Payment method must be Cash or Card.");
                paymentMethod = value;
            }
        }

        public Package Package { get { return package; } }
        public Cottage Cottage { get { return cottage; } }
        public int Guests { get { return guests; } }
        public DateTime VisitDate { get { return visitDate; } }
        public decimal PackageFee { get { return packageFee; } }
        public decimal CottageFee { get { return cottageFee; } }
        public decimal Total { get { return packageFee + cottageFee; } }

        public string VisitDateText
        {
            get { return visitDate.ToString("MMM d, yyyy", CultureInfo.InvariantCulture); }
        }

        // Changes the stay details and recomputes the fees. Each item prices itself.
        public void ChangeStay(Package newPackage, Cottage newCottage, int newGuests, DateTime newVisitDate)
        {
            if (newPackage == null) throw new ArgumentNullException(nameof(newPackage));
            if (newCottage == null) throw new ArgumentNullException(nameof(newCottage));
            if (newGuests < 1)
                throw new ArgumentException("At least 1 guest is required.");
            if (!newCottage.Fits(newGuests))
                throw new ArgumentException(newCottage.Name + " fits only " + newCottage.Capacity + " guests.");

            package = newPackage;
            cottage = newCottage;
            guests = newGuests;
            visitDate = newVisitDate.Date;
            packageFee = newPackage.ComputeCost(newGuests);
            cottageFee = newCottage.ComputeCost(newGuests);
        }
    }
}
