using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using TaxiProSystemV2.Core.Services;
using TaxiProSystemV2.Infrastructure.Repositories;
using TaxiProSystemV2.UI.Windows.Passenger;
using TaxiProSystemV2.UI.Windows.Driver; // 1. تأكد من وجود هذا الـ Namespace حيث توجد صفحة السائق
using TaxiProSystemV2.Core.Enums;

namespace TaxiProSystemV2.UI.Windows.Auth
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string phone = txtPhone.Text;
            string password = txtPassword.Password;

            // التحقق من المدخلات
            if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter Phone and Password", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var userRepo = new UserRepository();
                var user = userRepo.Login(phone, password);

                if (user != null)
                {
                    // 1. تخزين البيانات في الجلسة (Session) لاستخدامها لاحقاً
                    SessionManager.Instance.UserId = user.Id;
                    SessionManager.Instance.FullName = user.FullName;
                    SessionManager.Instance.UserRole = user.Role.ToString();

                    // 2. التوجيه حسب نوع المستخدم
                    if (user.Role == UserRole.Passenger)
                    {
                        // توجيه الراكب
                        NavigationService?.Navigate(new PassengerDashboard());
                    }
                    else if (user.Role == UserRole.Driver)
                    {
                        // 3. توجيه السائق (تم التعديل هنا)
                        // تأكد أن DriverDashboard هي Page وليست Window لأننا نستخدم NavigationService
                        NavigationService?.Navigate(new DriverDashboard());
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Phone or Password!", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("System Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSignUp_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RoleSelectionPage());
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}