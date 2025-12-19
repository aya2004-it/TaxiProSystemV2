using System;
using System.Data.SqlClient;
using System.Configuration; // تأكد من إضافة مرجع System.Configuration

namespace TaxiProSystemV2.Infrastructure.Database
{
    // Implementation of Singleton Pattern
    public class DatabaseHelper
    {
        // 1. متغير ثابت خاص لحفظ النسخة الوحيدة
        private static DatabaseHelper _instance;

        // قفل لضمان سلامة الخيوط (Thread Safety)
        private static readonly object _lock = new object();

        // نص الاتصال (يفضل جلبه من App.config لاحقاً)
        // قم بتعديل Server Name واسم القاعدة حسب جهازك
        private readonly string _connectionString = @"Server=.\SQLEXPRESS;Database=TaxiSystemDB;Integrated Security=True;";

        // 2. الكونستركتور خاص لمنع إنشاء كائنات من الخارج
        private DatabaseHelper()
        {
            // يمكن وضع كود تهيئة هنا إذا لزم الأمر
        }

        // 3. طريقة عامة ثابتة للوصول إلى النسخة
        public static DatabaseHelper Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new DatabaseHelper();
                    }
                    return _instance;
                }
            }
        }

        // دالة لإنشاء وفتح اتصال جديد عند الحاجة
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}