using TaxiProSystemV2.Core.Entities;

namespace TaxiProSystemV2.Core.Services
{
    public interface IUserRepository
    {
        // دالة لتسجيل راكب
        void AddPassenger(Passenger passenger);

        // دالة لتسجيل سائق
        void AddDriver(Driver driver);

        // دالة للتحقق من المستخدم (Login)
        User GetUserByPhoneAndPassword(string phone, string password);

        // التحقق من وجود الرقم مسبقاً
        bool IsPhoneExist(string phone);
    }
}