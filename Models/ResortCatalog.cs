using System;
using System.Collections.Generic;
using System.Linq;

namespace Rizzort.Models
{
    // The packages and cottages the resort offers. Edit the prices here.
    public static class ResortCatalog
    {
        private static readonly List<Package> packages = new List<Package>
        {
            new Package("Day Tour",   650m,  "8:00 AM – 5:00 PM"),
            new Package("Night Tour", 850m,  "6:00 PM – 12:00 AM"),
            new Package("Overnight",  1250m, "2:00 PM – 11:00 AM")
        };

        private static readonly List<Cottage> cottages = new List<Cottage>
        {
            new Cottage("Small Cottage",   500m,  6),
            new Cottage("Medium Cottage",  700m,  10),
            new Cottage("Large Cottage",   900m,  15),
            new Cottage("Family Cottage",  1200m, 20),
            new Cottage("Premium Cottage", 1500m, 20)
        };

        public static IReadOnlyList<Package> Packages { get { return packages; } }
        public static IReadOnlyList<Cottage> Cottages { get { return cottages; } }

        public static Package FindPackage(string name)
        {
            Package found = packages.FirstOrDefault(p => p.Name == name);
            if (found == null) throw new InvalidOperationException("Unknown package: " + name);
            return found;
        }

        public static Cottage FindCottage(string name)
        {
            Cottage found = cottages.FirstOrDefault(c => c.Name == name);
            if (found == null) throw new InvalidOperationException("Unknown cottage: " + name);
            return found;
        }
    }
}
