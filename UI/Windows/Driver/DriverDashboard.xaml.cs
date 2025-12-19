using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using TaxiProSystemV2.Core.Services;
using TaxiProSystemV2.Infrastructure.Repositories;
using TaxiProSystemV2.UI.Windows.Auth;

namespace TaxiProSystemV2.UI.Windows.Driver
{
    public partial class DriverDashboard : Page
    {
        private readonly TripRepository _tripRepository;
        private int _currentTripId;

        public DriverDashboard()
        {
            InitializeComponent();
            _tripRepository = new TripRepository();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            if (SessionManager.Instance.FullName != null)
                txtWelcome.Text = "Captain " + SessionManager.Instance.FullName;

            RefreshTripsList();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack) NavigationService.GoBack();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshTripsList();
        }

        private void RefreshTripsList()
        {
            try
            {
                // جلب الـ ID الخاص بالسائق الحالي
                int driverId = SessionManager.Instance.UserId;

                // جلب الرحلات المتاحة من قاعدة البيانات
                var trips = _tripRepository.GetAvailableTrips(driverId);

                // ربط القائمة بالبيانات
                TripsGrid.ItemsSource = trips;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading trips: " + ex.Message);
            }
        }

        // ==========================================
        // هذه الدالة هي الحل للمشكلة
        // ==========================================
        private void BtnAcceptTrip_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. الحصول على الزر الذي تم ضغطه
                var btn = sender as Button;

                // 2. الحصول على بيانات السطر الذي فيه الزر
                var selectedTrip = btn?.DataContext as AvailableTripDto;

                if (selectedTrip != null)
                {
                    _currentTripId = selectedTrip.Id;
                    int driverId = SessionManager.Instance.UserId;

                    // 3. تحديث قاعدة البيانات
                    _tripRepository.AcceptTrip(_currentTripId, driverId);

                    // 4. تحديث الواجهة: إخفاء القائمة وإظهار تفاصيل الرحلة الحالية
                    txtCurrentPassenger.Text = selectedTrip.PassengerName;
                    txtCurrentFrom.Text = selectedTrip.PickupLocation;
                    txtCurrentTo.Text = selectedTrip.DropoffLocation;
                    txtCurrentPrice.Text = selectedTrip.Price.ToString("0.00") + " LYD";

                    AvailableTripsPanel.Visibility = Visibility.Collapsed;
                    CurrentTripPanel.Visibility = Visibility.Visible;

                    BtnStartTrip.IsEnabled = true;
                    BtnEndTrip.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error accepting trip: " + ex.Message);
            }
        }

        private void BtnStartTrip_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _tripRepository.StartTrip(_currentTripId);
                BtnStartTrip.IsEnabled = false;
                BtnEndTrip.IsEnabled = true;
                MessageBox.Show("Trip Started!", "Status");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting trip: " + ex.Message);
            }
        }

        private void BtnEndTrip_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _tripRepository.CompleteTrip(_currentTripId);
                MessageBox.Show($"Trip Completed! You earned {txtCurrentPrice.Text}", "Success");

                CurrentTripPanel.Visibility = Visibility.Collapsed;
                AvailableTripsPanel.Visibility = Visibility.Visible;
                RefreshTripsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error completing trip: " + ex.Message);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionManager.Instance.Logout();
            NavigationService.Navigate(new LoginPage());
        }
    }
}