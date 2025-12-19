using System;
using System.Windows;
using System.Windows.Controls;
using TaxiProSystemV2.Core.Entities;      // تأكد من وجود هذا
using TaxiProSystemV2.Core.Enums;         // وهذا
using TaxiProSystemV2.Core.Patterns.Creational; // وهذا
using TaxiProSystemV2.Infrastructure.Repositories; // وهذا

namespace TaxiProSystemV2.UI.Windows.Auth
{
    public partial class RegisterPage : Page
    {
        private readonly UserRole _role;
        private readonly UserRepository _repository; // تعريف المستودع

        public RegisterPage(UserRole role)
        {
            InitializeComponent();
            _role = role;
            _repository = new UserRepository(); // تجهيز الاتصال بقاعدة البيانات
            SetupUI();
        }

        private void SetupUI()
        {
            if (_role == UserRole.Driver)
            {
                txtPageTitle.Text = "Captain Registration";
                DriverInfoPanel.Visibility = Visibility.Visible;
            }
            else
            {
                txtPageTitle.Text = "Passenger Registration";
                DriverInfoPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. التحقق من البيانات الأساسية (Validation بسيط)
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    MessageBox.Show("Please fill in all required fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 2. تحديد الجنس
                Gender selectedGender = (rbMale.IsChecked == true) ? Gender.Male : Gender.Female;

                // 3. عملية الحفظ حسب الدور
                if (_role == UserRole.Passenger)
                {
                    // إنشاء كائن الراكب
                    var passenger = UserFactory.CreatePassenger(
                        txtName.Text,
                        txtPhone.Text,
                        txtPass.Text,
                        selectedGender,
                        "Cash" // القيمة الافتراضية
                    );

                    // الحفظ في الداتابيز
                    _repository.AddPassenger(passenger);
                }
                else
                {
                    // التحقق من بيانات السيارة
                    if (string.IsNullOrWhiteSpace(txtModel.Text) || string.IsNullOrWhiteSpace(txtPlate.Text))
                    {
                        MessageBox.Show("Please fill in vehicle details.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // تحويل نوع السيارة من ComboBox
                    VehicleType vType = VehicleType.Economy; // افتراضي
                    if (cmbType.SelectedItem is ComboBoxItem item)
                    {
                        // تحويل النص إلى Enum (Economy, Luxury, SUV)
                        Enum.TryParse(item.Content.ToString(), out vType);
                    }

                    int carYear = 0;
                    int.TryParse(txtYear.Text, out carYear);

                    // إنشاء كائن السائق
                    var driver = UserFactory.CreateDriver(
                        txtName.Text,
                        txtPhone.Text,
                        txtPass.Text,
                        selectedGender,
                        txtModel.Text,
                        carYear,
                        txtPlate.Text,
                        "White", // لون افتراضي مؤقتاً
                        vType
                    );

                    // الحفظ في الداتابيز
                    _repository.AddDriver(driver);
                }

                // 4. نجاح العملية
                MessageBox.Show("Account Created Successfully! Please Login.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // العودة لصفحة تسجيل الدخول
                if (this.NavigationService != null && this.NavigationService.CanGoBack)
                {
                    // نرجع خطوتين للوراء (لتجاوز صفحة اختيار الدور) والعودة للوجين
                    // أو ببساطة ننتقل للوجين مباشرة
                    this.NavigationService.Navigate(new LoginPage());
                }
            }
            catch (Exception ex)
            {
                // في حال وجود خطأ (مثلاً الرقم مكرر)
                MessageBox.Show($"Registration Failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }
    }
}