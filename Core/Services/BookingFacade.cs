using System;
using TaxiProSystemV2.Core.Entities;
using TaxiProSystemV2.Core.Enums;
using TaxiProSystemV2.Core.Patterns.Creational;
using TaxiProSystemV2.Infrastructure.Repositories;

namespace TaxiProSystemV2.Core.Services
{
    public class BookingFacade
    {
        private readonly TripRepository _tripRepository;

        public BookingFacade()
        {
            _tripRepository = new TripRepository();
        }

        /// <summary>
        /// هذه الدالة هي الوحيدة التي ستتعامل معها الواجهة
        /// </summary>
        public Trip RequestNewRide(int passengerId, string from, string to, double distanceKm, VehicleType carType, string paymentMethod)
        {
            // 1. استخدام Builder لإنشاء وتجهيز الرحلة وحساب سعرها
            var builder = new TripBuilder();

            Trip newTrip = builder
                .SetPassenger(passengerId)
                .SetLocations(from, to)
                .CalculateFare(distanceKm, carType) // هنا يتم استدعاء Strategy Pattern داخلياً
                .SetPaymentMethod(paymentMethod)
                .Build();

            // 2. التحقق من صحة البيانات (إضافي)
            if (newTrip.Price <= 0)
                throw new Exception("Error calculating price.");

            // 3. الحفظ في قاعدة البيانات عبر Repository
            int tripId = _tripRepository.AddTrip(newTrip);

            // تحديث الـ ID للكائن المرجع
            newTrip.Id = tripId;

            return newTrip;
        }
    }
}