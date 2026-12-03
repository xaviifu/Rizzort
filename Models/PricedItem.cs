using System;

namespace Rizzort.Models
{
    // Base class for anything the resort charges for.
    public abstract class PricedItem
    {
        private readonly string name;
        private readonly decimal rate;

        protected PricedItem(string name, decimal rate)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("A name is required.", nameof(name));
            if (rate < 0)
                throw new ArgumentOutOfRangeException(nameof(rate), "The rate cannot be negative.");

            this.name = name;
            this.rate = rate;
        }

        public string Name { get { return name; } }
        public decimal Rate { get { return rate; } }

        // Each kind of item has its own pricing rule (polymorphism).
        public abstract decimal ComputeCost(int guests);

        // Describes how the rate is charged, e.g. "per guest".
        public abstract string RateUnit { get; }

        public override string ToString()
        {
            return name;
        }
    }
}
