using System;

namespace Rizzort.Models
{
    // A cottage. It is a flat price per day, no matter how many guests stay.
    public class Cottage : PricedItem
    {
        private readonly int capacity;

        public Cottage(string name, decimal ratePerDay, int capacity) : base(name, ratePerDay)
        {
            if (capacity < 1)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
            this.capacity = capacity;
        }

        public int Capacity { get { return capacity; } }

        public override string RateUnit { get { return "per day"; } }

        public bool Fits(int guests)
        {
            return guests >= 1 && guests <= capacity;
        }

        public override decimal ComputeCost(int guests)
        {
            return Rate;
        }
    }
}
