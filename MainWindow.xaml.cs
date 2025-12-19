using System;
using System.Windows;
using System.Windows.Input;
using TaxiProSystemV2.UI.Windows.Auth;
using TaxiProSystemV2.UI.Windows.Shared;

namespace TaxiProSystemV2
{
    public partial class MainWindow : Window
    {
        private MapWindow _mapWindow;

        public MainWindow()
        {
            InitializeComponent();

            // ربط الأحداث
            this.Loaded += MainWindow_Loaded;
            this.LocationChanged += UpdateMapPosition;
            this.SizeChanged += UpdateMapPosition;
            this.StateChanged += MainWindow_StateChanged;
            this.Closed += MainWindow_Closed;
        }

        // لتحريك النافذة عند السحب من أي مكان فارغ
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // إنشاء الخريطة
            _mapWindow = new MapWindow();
            UpdateMapPosition(null, null);
            _mapWindow.Show();

            // جعل الخريطة هي المالك لتبقى النافذة الرئيسية فوقها دائماً
            this.Owner = _mapWindow;

            // الانتقال لصفحة تسجيل الدخول
            MainFrame.Navigate(new LoginPage());
        }

        // دالة الوسيط (Mediator): تستقبل الإحداثيات وترسلها للخريطة
        public void DrawRoute(double startLat, double startLng, double endLat, double endLng)
        {
            if (_mapWindow != null)
            {
                // تجهيز كود الجافا سكريبت
                // نستخدم InvariantCulture لضمان كتابة الفواصل العشرية كنقاط (.) وليس فواصل (,)
                string script = $"drawRoute({startLat.ToString(System.Globalization.CultureInfo.InvariantCulture)}, " +
                                $"{startLng.ToString(System.Globalization.CultureInfo.InvariantCulture)}, " +
                                $"{endLat.ToString(System.Globalization.CultureInfo.InvariantCulture)}, " +
                                $"{endLng.ToString(System.Globalization.CultureInfo.InvariantCulture)})";

                // تنفيذ الأمر في الخريطة
                _mapWindow.ExecuteScript(script);
            }
        }

        private void UpdateMapPosition(object sender, EventArgs e)
        {
            if (_mapWindow != null)
            {
                _mapWindow.Left = this.Left;
                _mapWindow.Top = this.Top;
                _mapWindow.Width = this.ActualWidth;
                _mapWindow.Height = this.ActualHeight;
            }
        }

        private void MainWindow_StateChanged(object sender, EventArgs e)
        {
            if (_mapWindow != null)
                _mapWindow.WindowState = this.WindowState;
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            _mapWindow?.Close();
            Application.Current.Shutdown();
        }
    }
}