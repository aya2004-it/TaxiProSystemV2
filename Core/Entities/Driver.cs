using TaxiProSystemV2.Core.Enums;

namespace TaxiProSystemV2.Core.Entities
{
    public class Driver : User
    {
        public string VehicleModel { get; set; }
        public int VehicleYear { get; set; }
        public string VehiclePlate { get; set; }
        public string VehicleColor { get; set; }
        public VehicleType VehicleType { get; set; }
        public decimal TotalEarnings { get; set; }
        public double AverageRating { get; set; }
        public int TotalTrips { get; set; }
    }
}