using System.Windows;
using System.Windows.Controls;
using TaxiProSystemV2.Core.Enums;

namespace TaxiProSystemV2.UI.Windows.Auth
{
    public partial class RoleSelectionPage : Page
    {
        public RoleSelectionPage()
        {
            InitializeComponent();
        }

        private void BtnPassenger_Click(object sender, RoutedEventArgs e)
        {
            // التصحيح: إضافة this. وعلامة ? لتجنب الخطأ إذا كانت القيمة null
            this.NavigationService?.Navigate(new RegisterPage(UserRole.Passenger));
        }

        private void BtnDriver_Click(object sender, RoutedEventArgs e)
        {
            // التصحيح
            this.NavigationService?.Navigate(new RegisterPage(UserRole.Driver));
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            // التصحيح: التأكد من إمكانية الرجوع
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }
    }
}