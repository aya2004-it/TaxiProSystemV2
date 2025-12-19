using TaxiProSystemV2.Core.Entities;
using TaxiProSystemV2.Core.Enums;

namespace TaxiProSystemV2.Core.Patterns.Creational
{
    // Simple Factory Pattern
    // وظيفته: تجميع البيانات وإنشاء الكائن المناسب
    public static class UserFactory
    {
        public static Passenger CreatePassenger(string name, string phone, string password, Gender gender, string paymentMethod)
        {
            return new Passenger
            {
                FullName = name,
                PhoneNumber = phone,
                Password = password,
                Gender = gender,
                Role = UserRole.Passenger,
                PreferredPayment = paymentMethod,
                CreatedAt = System.DateTime.Now
            };
        }

        public static Driver CreateDriver(string name, string phone, string password, Gender gender,
                                          string carModel, int carYear, string plate, string color, VehicleType type)
        {
            return new Driver
            {
                FullName = name,
                PhoneNumber = phone,
                Password = password,
                Gender = gender,
                Role = UserRole.Driver,

                // بيانات السيارة
                VehicleModel = carModel,
                VehicleYear = carYear,
                VehiclePlate = plate,
                VehicleColor = color,
                VehicleType = type,

                // القيم الافتراضية
                CreatedAt = System.DateTime.Now,
                TotalEarnings = 0,
                AverageRating = 5.0,
                TotalTrips = 0
            };
        }
    }
}