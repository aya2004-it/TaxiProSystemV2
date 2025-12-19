using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TaxiProSystemV2.Core.Entities;
using TaxiProSystemV2.Core.Enums;
using TaxiProSystemV2.Infrastructure.Database;

namespace TaxiProSystemV2.Infrastructure.Repositories
{
    // DTO لعرض سجل الرحلات للراكب
    public class TripHistoryDto
    {
        public string Date { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Price { get; set; }
        public string Status { get; set; }
    }

    // DTO لعرض الرحلات المتاحة للسائق
    public class AvailableTripDto
    {
        public int Id { get; set; }
        public string PickupLocation { get; set; }
        public string DropoffLocation { get; set; }
        public decimal Price { get; set; }
        public string PassengerName { get; set; }
    }

    public class TripRepository
    {
        // 1. إضافة رحلة (للراكب)
        public int AddTrip(Trip trip)
        {
            int newTripId = 0;
            var conn = DatabaseHelper.Instance.GetConnection();

            string query = @"
                INSERT INTO Trips 
                (PassengerId, PickupLocation, DropoffLocation, Status, Price, RequestedTime, PaymentMethod, RequestedVehicleType)
                OUTPUT INSERTED.Id
                VALUES 
                (@PassId, @Pickup, @Dropoff, @Status, @Price, @ReqTime, @PayMethod, @VehType)";

            if (conn.State != ConnectionState.Open) conn.Open();

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PassId", trip.PassengerId);
                cmd.Parameters.AddWithValue("@Pickup", trip.PickupLocation);
                cmd.Parameters.AddWithValue("@Dropoff", trip.DropoffLocation);
                cmd.Parameters.AddWithValue("@Status", trip.Status.ToString());
                cmd.Parameters.AddWithValue("@Price", trip.Price);
                cmd.Parameters.AddWithValue("@ReqTime", trip.RequestedTime);
                cmd.Parameters.AddWithValue("@PayMethod", trip.PaymentMethod.HasValue ? trip.PaymentMethod.ToString() : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@VehType", trip.RequestedVehicleType.ToString());

                newTripId = (int)cmd.ExecuteScalar();
            }
            return newTripId;
        }

        // 2. جلب سجل الراكب
        public List<TripHistoryDto> GetPassengerHistory(int passengerId)
        {
            var history = new List<TripHistoryDto>();
            var conn = DatabaseHelper.Instance.GetConnection();

            string query = @"SELECT RequestedTime, PickupLocation, DropoffLocation, Price, Status 
                             FROM Trips WHERE PassengerId = @Pid ORDER BY RequestedTime DESC";

            if (conn.State != ConnectionState.Open) conn.Open();

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Pid", passengerId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        history.Add(new TripHistoryDto
                        {
                            Date = Convert.ToDateTime(reader["RequestedTime"]).ToString("yyyy-MM-dd HH:mm"),
                            From = reader["PickupLocation"].ToString(),
                            To = reader["DropoffLocation"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]).ToString("0.00") + " LYD",
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }
            return history;
        }

        // 3. جلب الرحلات المتاحة (المطابقة الذكية)
        public List<AvailableTripDto> GetAvailableTrips(int driverId)
        {
            var trips = new List<AvailableTripDto>();
            var conn = DatabaseHelper.Instance.GetConnection();

            string query = @"
                DECLARE @MyCarType NVARCHAR(50);
                SELECT @MyCarType = VehicleType FROM Drivers WHERE DriverId = @Did;

                SELECT t.Id, t.PickupLocation, t.DropoffLocation, t.Price, u.FullName as PassengerName
                FROM Trips t
                JOIN Users u ON t.PassengerId = u.Id
                WHERE t.Status = 'Pending' 
                AND LOWER(LTRIM(RTRIM(t.RequestedVehicleType))) = LOWER(LTRIM(RTRIM(@MyCarType)));";

            if (conn.State != ConnectionState.Open) conn.Open();

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Did", driverId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        trips.Add(new AvailableTripDto
                        {
                            Id = (int)reader["Id"],
                            PickupLocation = reader["PickupLocation"].ToString(),
                            DropoffLocation = reader["DropoffLocation"].ToString(),
                            Price = (decimal)reader["Price"],
                            PassengerName = reader["PassengerName"].ToString()
                        });
                    }
                }
            }
            return trips;
        }

        // 4. قبول الرحلة
        public void AcceptTrip(int tripId, int driverId)
        {
            UpdateTripStatus(tripId, driverId, "Accepted", "AcceptedTime");
        }

        // 5. بدء الرحلة (جديد)
        public void StartTrip(int tripId)
        {
            UpdateTripStatus(tripId, null, "InProgress", "StartedTime");
        }

        // 6. إنهاء الرحلة (جديد)
        public void CompleteTrip(int tripId)
        {
            UpdateTripStatus(tripId, null, "Completed", "CompletedTime");
        }

        // دالة مساعدة لتحديث الحالة (لتقليل تكرار الكود)
        private void UpdateTripStatus(int tripId, int? driverId, string status, string timeColumn)
        {
            var conn = DatabaseHelper.Instance.GetConnection();
            string driverUpdate = driverId.HasValue ? "DriverId = @Did," : "";

            string query = $@"
                UPDATE Trips 
                SET {driverUpdate} Status = @Status, {timeColumn} = GETDATE()
                WHERE Id = @Tid";

            if (conn.State != ConnectionState.Open) conn.Open();

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (driverId.HasValue) cmd.Parameters.AddWithValue("@Did", driverId.Value);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Tid", tripId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}