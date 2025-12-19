using System;
using TaxiProSystemV2.Core.Entities;
using TaxiProSystemV2.Core.Enums;
using TaxiProSystemV2.Core.Patterns.Behavioral.PricingStrategy;

namespace TaxiProSystemV2.Core.Patterns.Creational
{
    public class TripBuilder
    {
        private Trip _trip;

        public TripBuilder()
        {
            // عند البدء، ننشئ رحلة فارغة بحالة مبدئية
            _trip = new Trip
            {
                Status = TripStatus.Pending,
                RequestedTime = DateTime.Now,
                DriverId = null // لا يوجد سائق في البداية
            };
        }

        // 1. تحديد الراكب
        public TripBuilder SetPassenger(int passengerId)
        {
            _trip.PassengerId = passengerId;
            return this;
        }

        // 2. تحديد الموقع والوجهة
        public TripBuilder SetLocations(string pickup, string dropoff)
        {
            _trip.PickupLocation = pickup;
            _trip.DropoffLocation = dropoff;
            return this;
        }

        // 3. حساب السعر وتحديد نوع السيارة (هنا كان الخطأ) 🔴
        public TripBuilder CalculateFare(double distanceKm, VehicleType vehicleType)
        {
            // أولاً: نحفظ نوع السيارة المطلوب في الرحلة (هذا السطر كان ناقصاً!) ✅
            _trip.RequestedVehicleType = vehicleType;

            // ثانياً: نختار الاستراتيجية المناسبة لحساب السعر
            IPricingStrategy strategy;

            switch (vehicleType)
            {
                case VehicleType.Luxury:
                    strategy = new LuxuryPricingStrategy();
                    break;
                case VehicleType.SUV:
                    strategy = new SuvPricingStrategy();
                    break;
                default: // Economy is default
                    strategy = new EconomyPricingStrategy();
                    break;
            }

            // تطبيق الاستراتيجية وحفظ السعر
            _trip.Price = strategy.CalculatePrice(distanceKm);
            return this;
        }

        // 4. تحديد طريقة الدفع
        public TripBuilder SetPaymentMethod(string methodStr)
        {
            if (Enum.TryParse(methodStr, out PaymentMethod method))
            {
                _trip.PaymentMethod = method;
            }
            else
            {
                _trip.PaymentMethod = PaymentMethod.Cash; // الافتراضي
            }
            return this;
        }

        // 5. بناء الرحلة النهائية
        public Trip Build()
        {
            if (_trip.PassengerId == 0)
                throw new Exception("Passenger ID is required");

            if (string.IsNullOrEmpty(_trip.PickupLocation) || string.IsNullOrEmpty(_trip.DropoffLocation))
                throw new Exception("Locations are required");

            return _trip;
        }
    }
}