using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media; // لتغيير الألوان
using TaxiProSystemV2.Core.Enums;
using TaxiProSystemV2.Core.Services;
using TaxiProSystemV2.Infrastructure.Repositories;
using TaxiProSystemV2.UI.Windows.Auth;

namespace TaxiProSystemV2.UI.Windows.Passenger
{
    public partial class PassengerDashboard : Page
    {
        private readonly double _currentLat = 32.3754;
        private readonly double _currentLng = 15.0920;
        private VehicleType _selectedVehicleType = VehicleType.Economy; // الافتراضي
        private double _tripDistance = 5.0; // مسافة افتراضية للتجربة

        public PassengerDashboard()
        {
            InitializeComponent();
            LoadUserProfile();
        }

        private void LoadUserProfile()
        {
            TxtProfileName.Text = SessionManager.Instance.FullName ?? "Guest";
        }

        // ============================
        // 1. اختيار الوجهة (يظهر زر التأكيد)
        // ============================
        private void CmbDestinations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbDestinations.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag != null)
            {
                // إظهار البانل الأول (زر التأكيد فقط)
                BottomPanel_Step1.Visibility = Visibility.Visible;
                BottomPanel_Step2.Visibility = Visibility.Collapsed; // ضمان إخفاء القائمة الثانية

                // كود رسم الخريطة
                try
                {
                    string[] coords = selectedItem.Tag.ToString().Split(',');
                    double destLat = double.Parse(coords[0], System.Globalization.CultureInfo.InvariantCulture);
                    double destLng = double.Parse(coords[1], System.Globalization.CultureInfo.InvariantCulture);

                    var mainWindow = Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null) mainWindow.DrawRoute(_currentLat, _currentLng, destLat, destLng);
                }
                catch { }
            }
        }

        // ============================
        // 2. زر Confirm (يظهر قائمة السيارات)
        // ============================
        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            // إخفاء الزر الأول
            BottomPanel_Step1.Visibility = Visibility.Collapsed;

            // إظهار القائمة التفصيلية
            BottomPanel_Step2.Visibility = Visibility.Visible;

            // حساب الأسعار وعرضها
            CalculateAndShowPrices();
        }

        private void CalculateAndShowPrices()
        {
            // أسعار تقريبية بناءً على المسافة
            var bookingFacade = new BookingFacade();
            // ملاحظة: هنا سنحسب الأسعار فقط للعرض (Simulation)

            txtPriceEconomy.Text = (5 + _tripDistance * 2).ToString("0.00") + " LYD"; // معادلة الاقتصادي
            txtPriceLuxury.Text = (15 + _tripDistance * 5).ToString("0.00") + " LYD"; // معادلة الفاخر
            txtPriceSUV.Text = (10 + _tripDistance * 3.5).ToString("0.00") + " LYD"; // معادلة العائلي
        }

        // ============================
        // 3. اختيار نوع السيارة (تغيير اللون)
        // ============================
        private void OnCarTypeSelected(object sender, MouseButtonEventArgs e)
        {
            // إعادة تلوين الكل للون الرمادي الفاتح
            OptionEconomy.BorderBrush = Brushes.Transparent;
            OptionEconomy.Background = new SolidColorBrush(Color.FromRgb(248, 248, 248)); // #F8F8F8

            OptionLuxury.BorderBrush = Brushes.Transparent;
            OptionLuxury.Background = new SolidColorBrush(Color.FromRgb(248, 248, 248));

            OptionSUV.BorderBrush = Brushes.Transparent;
            OptionSUV.Background = new SolidColorBrush(Color.FromRgb(248, 248, 248));

            // تحديد العنصر المختار
            if (sender is Border selectedBorder)
            {
                // تمييز العنصر المختار بإطار أخضر ولون خلفية فاتح جداً
                selectedBorder.BorderBrush = Brushes.Green;
                selectedBorder.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233)); // Light Green

                if (selectedBorder.Tag.ToString() == "Economy") _selectedVehicleType = VehicleType.Economy;
                if (selectedBorder.Tag.ToString() == "Luxury") _selectedVehicleType = VehicleType.Luxury;
                if (selectedBorder.Tag.ToString() == "SUV") _selectedVehicleType = VehicleType.SUV;

                // تفعيل زر الحجز
                BtnBookRide.IsEnabled = true;
            }
        }

        // ============================
        // 4. زر الرجوع (إلغاء القائمة)
        // ============================
        private void BtnCancelSelection_Click(object sender, RoutedEventArgs e)
        {
            BottomPanel_Step2.Visibility = Visibility.Collapsed;
            BottomPanel_Step1.Visibility = Visibility.Visible;
            BtnBookRide.IsEnabled = false;
        }

        // ============================
        // 5. زر طلب الرحلة النهائي
        // ============================
        private void BtnBookRide_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var facade = new BookingFacade();
                string destination = ((ComboBoxItem)CmbDestinations.SelectedItem).Content.ToString();

                facade.RequestNewRide(
                    SessionManager.Instance.UserId,
                    "Current Location",
                    destination,
                    _tripDistance,
                    _selectedVehicleType,
                    "Cash"
                );

                MessageBox.Show("Ride Requested Successfully! Searching for drivers...", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // إعادة تعيين الواجهة
                BottomPanel_Step2.Visibility = Visibility.Collapsed;
                CmbDestinations.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ============================
        // 6. القائمة الجانبية
        // ============================
        private void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            LoadRideHistory();
            SideMenuGrid.Visibility = Visibility.Visible;
        }

        // (تم تصحيح هذا السطر: استخدام RoutedEventArgs بدلاً من MouseButtonEventArgs)
        private void CloseMenu_Click(object sender, RoutedEventArgs e)
        {
            SideMenuGrid.Visibility = Visibility.Collapsed;
        }

        private void LoadRideHistory()
        {
            try
            {
                var repo = new TripRepository();
                LstHistory.ItemsSource = repo.GetPassengerHistory(SessionManager.Instance.UserId);
            }
            catch { }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionManager.Instance.Logout();
            NavigationService.Navigate(new LoginPage());
        }
    }
}