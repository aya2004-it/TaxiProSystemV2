using TaxiProSystemV2.Core.Enums;

namespace TaxiProSystemV2.Core.Services
{
    // Singleton Pattern
    public class SessionManager
    {
        private static SessionManager _instance;
        public static SessionManager Instance => _instance ?? (_instance = new SessionManager());

        // البيانات اللي نبي نحفظها في الذاكرة
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string UserRole { get; set; } // بنخليه string هنا لسهولة العرض

        private SessionManager() { }

        public void Logout()
        {
            UserId = 0;
            FullName = null;
            UserRole = null;
        }
    }
}