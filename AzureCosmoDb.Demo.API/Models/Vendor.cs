namespace AzureCosmoDb.Demo.API.Models
{
    using System.Collections.Generic;

    public class Vendor
    {
        public string Id { get; set; }
        public string VendorType { get; set; }  // photographer, caterer, decorator, etc.

        public string Name { get; set; }
        public string OwnerName { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; }
        public string GstNumber { get; set; }

        public string City { get; set; }
        public string Locality { get; set; }

        public List<string> Services { get; set; } = new();
        public Dictionary<string, object> Pricing { get; set; } = new();
        public List<string> PortfolioImages { get; set; } = new();

        public List<string> CuisineSpeciality { get; set; } = new();   // for caterers
        public List<string> Themes { get; set; } = new();               // for decorators
        public List<string> Equipment { get; set; } = new();            // for DJs

        public double Rating { get; set; }
        public bool IsActive { get; set; }
    }

}
