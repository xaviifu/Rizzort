namespace Rizzort.Models
{
    // A tour package. The price grows with the number of guests.
    public class Package : PricedItem
    {
        private readonly string hours;

        public Package(string name, decimal ratePerGuest, string hours) : base(name, ratePerGuest)
        {
            this.hours = hours;
        }

        public string Hours { get { return hours; } }

        public override string RateUnit { get { return "per guest"; } }

        public override decimal ComputeCost(int guests)
        {
            return Rate * guests;
        }
    }
}
