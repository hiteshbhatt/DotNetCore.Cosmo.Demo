namespace AzureCosmoDb.Demo.API.Models
{
    using System.Collections.Generic;
    /*{
  "id": "venue-005",
  "vendorId": "vendor-105",
  "name": "Skyline Terrace",
  "city": "Hyderabad",
  "locality": "Banjara Hills",
  "location": {
    "lat": 17.4156,
    "lng": 78.4483
  },
  "capacity": {
    "min": 50,
    "max": 200
  },
  "pricing": {
    "perPlateVeg": 1300,
    "perPlateNonVeg": 1600,
    "hallRent": 60000
  },
  "amenities": ["Rooftop", "Sound System", "LED Wall", "City View"],
  "images": [],
  "rating": 4.6,
  "isActive": true
}
*/
    public class Venue
    {
        public string Id { get; set; }
        public string VendorId { get; set; }
        public string Name { get; set; }

        public string City { get; set; }
        public string Locality { get; set; }

        public GeoLocation Location { get; set; }
        public VenueCapacity Capacity { get; set; }
        public VenuePricing Pricing { get; set; }

        public List<string> Amenities { get; set; } = new();
        public List<string> Images { get; set; } = new();

        public double Rating { get; set; }
        public bool IsActive { get; set; }
    }

    public class GeoLocation
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }

    public class VenueCapacity
    {
        public int Min { get; set; }
        public int Max { get; set; }
    }

    public class VenuePricing
    {
        public double PerPlateVeg { get; set; }
        public double PerPlateNonVeg { get; set; }
        public double HallRent { get; set; }
    }

}
