using System;
using System.Linq;
using Rizzort.Data;
using Rizzort.Models;

namespace Rizzort.Services
{
    // Business rules for reservations. The forms call this class instead of
    // doing calculations and database work inside button clicks.
    public class BookingService
    {
        private readonly BookingRepository repository;

        public BookingService() : this(new BookingRepository())
        {
        }

        public BookingService(BookingRepository repository)
        {
            if (repository == null) throw new ArgumentNullException(nameof(repository));
            this.repository = repository;
        }

        // Package + cottage total. Each PricedItem uses its own rule (polymorphism).
        public static decimal CalculateTotal(Package package, Cottage cottage, int guests)
        {
            PricedItem[] items = { package, cottage };
            return items.Sum(item => item.ComputeCost(guests));
        }

        public static void ValidateVisitDate(DateTime visitDate)
        {
            if (visitDate.Date < DateTime.Today)
                throw new ArgumentException("The visit date cannot be in the past.");
        }

        // Creates and saves a new booking.
        public Booking Create(string guestName, string email, string mobile, Package package, Cottage cottage,
                              int guests, DateTime visitDate, string paymentMethod, string createdBy)
        {
            ValidateVisitDate(visitDate);
            var booking = new Booking(guestName, email, mobile, package, cottage, guests, visitDate,
                                      paymentMethod, createdBy);
            repository.Add(booking);
            return booking;
        }

        public void Update(Booking booking)
        {
            if (!repository.Update(booking))
                throw new InvalidOperationException("That reservation no longer exists.");
        }

        public void Delete(int id)
        {
            if (!repository.Delete(id))
                throw new InvalidOperationException("That reservation no longer exists.");
        }
    }
}
