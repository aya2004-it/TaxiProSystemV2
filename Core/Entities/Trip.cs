using System;
using TaxiProSystemV2.Core.Enums;

namespace TaxiProSystemV2.Core.Entities
{
    public class Trip
    {
        public int Id { get; set; }
        public int PassengerId { get; set; }
        public int? DriverId { get; set; } // يقبل Null لأن الرحلة في البداية بدون سائق
        public string PickupLocation { get; set; }
        public string DropoffLocation { get; set; }

        // --- التعديل الجديد: نوع السيارة المطلوبة ---
        public VehicleType RequestedVehicleType { get; set; }
        // -------------------------------------------

        public TripStatus Status { get; set; }
        public decimal Price { get; set; }
        public DateTime RequestedTime { get; set; }
        public DateTime? AcceptedTime { get; set; }
        public DateTime? StartedTime { get; set; }
        public DateTime? CompletedTime { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public int? Rating { get; set; }
        public string Feedback { get; set; }
    }
}