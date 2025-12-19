using System;
using System.Data.SqlClient;
using TaxiProSystemV2.Core.Entities;
using TaxiProSystemV2.Core.Enums;
using TaxiProSystemV2.Infrastructure.Database; // تأكد أن هذا الـ Namespace موجود لديك

namespace TaxiProSystemV2.Infrastructure.Repositories
{
    public class UserRepository
    {
        // =========================================================
        //  1. إضافة راكب (Add Passenger)
        // =========================================================
        public void AddPassenger(Passenger passenger)
        {
            using (var conn = DatabaseHelper.Instance.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // أ. إدخال البيانات الأساسية في جدول Users والحصول على الـ ID
                        int userId = InsertUserBase(passenger, conn, transaction);

                        // ب. إدخال البيانات التفصيلية في جدول Passengers
                        // نستخدم PassengerId وهو نفسه الـ userId الذي حصلنا عليه
                        string query = "INSERT INTO Passengers (PassengerId, PreferredPayment, TotalRides) VALUES (@Id, @Payment, 0)";

                        using (var cmd = new SqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Id", userId);
                            cmd.Parameters.AddWithValue("@Payment", passenger.PreferredPayment ?? (object)DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // اعتماد العملية
                    }
                    catch
                    {
                        transaction.Rollback(); // التراجع عند الخطأ
                        throw;
                    }
                }
            }
        }

        // =========================================================
        //  2. إضافة سائق (Add Driver)
        // =========================================================
        public void AddDriver(Driver driver)
        {
            using (var conn = DatabaseHelper.Instance.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // أ. إدخال البيانات الأساسية في جدول Users
                        int userId = InsertUserBase(driver, conn, transaction);

                        // ب. إدخال البيانات التفصيلية في جدول Drivers
                        // لاحظ تطابق أسماء الأعمدة مع قاعدة البيانات التي أرسلتها (VehicleModel, VehiclePlate...)
                        string query = @"INSERT INTO Drivers 
                                       (DriverId, VehicleModel, VehicleYear, VehiclePlate, VehicleColor, VehicleType, TotalEarnings, AverageRating, TotalTrips) 
                                       VALUES 
                                       (@Id, @Model, @Year, @Plate, @Color, @Type, 0, 5.0, 0)";

                        using (var cmd = new SqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Id", userId);
                            cmd.Parameters.AddWithValue("@Model", driver.VehicleModel);
                            cmd.Parameters.AddWithValue("@Year", driver.VehicleYear);
                            cmd.Parameters.AddWithValue("@Plate", driver.VehiclePlate);
                            cmd.Parameters.AddWithValue("@Color", driver.VehicleColor);
                            cmd.Parameters.AddWithValue("@Type", driver.VehicleType.ToString()); // Economy, Luxury...
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // =========================================================
        //  3. دالة تسجيل الدخول (Login) - الميزة الجديدة
        // =========================================================
        public User Login(string phone, string password)
        {
            using (var conn = DatabaseHelper.Instance.GetConnection())
            {
                conn.Open();

                // 1. البحث في الجدول الرئيسي Users أولاً
                string queryUser = "SELECT Id, FullName, PhoneNumber, Password, UserRole, Gender FROM Users WHERE PhoneNumber = @Phone AND Password = @Pass";

                // متغيرات سنحتاجها لجلب باقي التفاصيل
                int userId = 0;
                string fullName = "";
                UserRole role = UserRole.Passenger;
                Gender gender = Gender.Male;

                using (var cmd = new SqlCommand(queryUser, conn))
                {
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Pass", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // وجدنا المستخدم، نحفظ بياناته الأساسية مؤقتاً
                            userId = (int)reader["Id"];
                            fullName = reader["FullName"].ToString();
                            role = (UserRole)Enum.Parse(typeof(UserRole), reader["UserRole"].ToString());
                            gender = (Gender)Enum.Parse(typeof(Gender), reader["Gender"].ToString());
                        }
                        else
                        {
                            return null; // البيانات خطأ أو المستخدم غير موجود
                        }
                    }
                    // تم إغلاق الـ Reader هنا تلقائياً لكي نستطيع فتح استعلام جديد
                }

                // 2. بناءً على الدور (Role)، نجلب البيانات من الجدول الفرعي
                if (role == UserRole.Passenger)
                {
                    // جلب تفاصيل الراكب
                    string queryPass = "SELECT PreferredPayment FROM Passengers WHERE PassengerId = @Id";
                    using (var cmd = new SqlCommand(queryPass, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", userId);
                        var payment = cmd.ExecuteScalar()?.ToString();

                        return new Passenger
                        {
                            Id = userId,
                            FullName = fullName,
                            PhoneNumber = phone,
                            Password = password,
                            Role = role,
                            Gender = gender,
                            PreferredPayment = payment
                        };
                    }
                }
                else if (role == UserRole.Driver)
                {
                    // جلب تفاصيل السائق
                    string queryDriver = "SELECT VehicleModel, VehicleYear, VehiclePlate, VehicleColor, VehicleType FROM Drivers WHERE DriverId = @Id";
                    using (var cmd = new SqlCommand(queryDriver, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", userId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Driver
                                {
                                    Id = userId,
                                    FullName = fullName,
                                    PhoneNumber = phone,
                                    Password = password,
                                    Role = role,
                                    Gender = gender,

                                    // بيانات السيارة من جدول Drivers
                                    VehicleModel = reader["VehicleModel"].ToString(),
                                    VehicleYear = (int)reader["VehicleYear"],
                                    VehiclePlate = reader["VehiclePlate"].ToString(),
                                    VehicleColor = reader["VehicleColor"].ToString(),
                                    VehicleType = (VehicleType)Enum.Parse(typeof(VehicleType), reader["VehicleType"].ToString())
                                };
                            }
                        }
                    }
                }

                return null; // احتياطاً
            }
        }

        // =========================================================
        //  دوال مساعدة (Helpers)
        // =========================================================

        // دالة خاصة للإدخال في جدول Users (لتقليل تكرار الكود)
        private int InsertUserBase(User user, SqlConnection conn, SqlTransaction transaction)
        {
            // نستخدم OUTPUT INSERTED.Id لنحصل على الآيدي الجديد في نفس الأمر
            string query = @"INSERT INTO Users (FullName, PhoneNumber, Password, UserRole, Gender) 
                             OUTPUT INSERTED.Id 
                             VALUES (@Name, @Phone, @Pass, @Role, @Gender)";

            using (var cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Name", user.FullName);
                cmd.Parameters.AddWithValue("@Phone", user.PhoneNumber);
                cmd.Parameters.AddWithValue("@Pass", user.Password);
                cmd.Parameters.AddWithValue("@Role", user.Role.ToString());
                cmd.Parameters.AddWithValue("@Gender", user.Gender.ToString());

                return (int)cmd.ExecuteScalar(); // إرجاع الـ ID الجديد
            }
        }

        public bool IsPhoneExist(string phone)
        {
            using (var conn = DatabaseHelper.Instance.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(1) FROM Users WHERE PhoneNumber = @Phone";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }
    }
}