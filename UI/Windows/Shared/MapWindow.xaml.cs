using System;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace TaxiProSystemV2.UI.Windows.Shared
{
    public partial class MapWindow : Window
    {
        public MapWindow()
        {
            InitializeComponent();
            InitializeAsync();
        }

        private async void InitializeAsync()
        {
            try
            {
                // تهيئة بيئة المتصفح
                await MapWebView.EnsureCoreWebView2Async();

                // سنقوم بحقن كود HTML يحتوي على مكتبة Leaflet (للخريطة) و OSRM (للمسارات)
                // هذا الكود يعمل بدون إنترنت إذا حفظت الملفات محلياً، لكن الآن سيعتمد على روابط CDN سريعة
                string mapHtml = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8' />
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    
    <link rel=""stylesheet"" href=""https://unpkg.com/leaflet@1.7.1/dist/leaflet.css"" />
    <link rel=""stylesheet"" href=""https://unpkg.com/leaflet-routing-machine@3.2.12/dist/leaflet-routing-machine.css"" />

    <style>
        body, html { margin: 0; padding: 0; height: 100%; width: 100%; }
        #map { height: 100%; width: 100%; }
        /* إخفاء صندوق التوجيهات الكتابية للحفاظ على نظافة الواجهة */
        .leaflet-routing-container { display: none !important; }
    </style>
</head>
<body>
    <div id='map'></div>

    <script src=""https://unpkg.com/leaflet@1.7.1/dist/leaflet.js""></script>
    <script src=""https://unpkg.com/leaflet-routing-machine@3.2.12/dist/leaflet-routing-machine.js""></script>

    <script>
        var map;
        var routingControl;
        var startMarker;
        var endMarker;

        // 1. تهيئة الخريطة (نقطة البداية: وسط مصراتة)
        function initMap() {
            map = L.map('map', { zoomControl: false }).setView([32.3754, 15.0920], 13);

            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                attribution: '© OpenStreetMap contributors'
            }).addTo(map);
        }

        // 2. دالة لاستقبال أوامر من C# لتحديد الموقع الحالي
        function setStartLocation(lat, lng) {
            if (startMarker) map.removeLayer(startMarker);
            
            // أيقونة زرقاء للموقع الحالي
            startMarker = L.marker([lat, lng]).addTo(map)
                .bindPopup('موقعك الحالي').openPopup();
            
            map.setView([lat, lng], 15);
        }

        // 3. دالة لرسم المسار بين نقطتين
        function drawRoute(startLat, startLng, endLat, endLng) {
            
            // تنظيف المسار القديم إن وجد
            if (routingControl) {
                map.removeControl(routingControl);
            }

            // إضافة دبوس الوجهة
            if (endMarker) map.removeLayer(endMarker);
            endMarker = L.marker([endLat, endLng]).addTo(map);

            // إنشاء المسار باستخدام خدمة OSRM المجانية
            routingControl = L.Routing.control({
                waypoints: [
                    L.latLng(startLat, startLng),
                    L.latLng(endLat, endLng)
                ],
                lineOptions: {
                    styles: [{color: 'blue', opacity: 0.7, weight: 5}]
                },
                createMarker: function() { return null; }, // لا ننشئ دبابيس إضافية
                addWaypoints: false,
                draggableWaypoints: false,
                fitSelectedRoutes: true
            }).addTo(map);
        }

        // تشغيل الخريطة عند التحميل
        initMap();

    </script>
</body>
</html>";

                // تحميل الكود في المتصفح
                MapWebView.NavigateToString(mapHtml);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Map Error: " + ex.Message);
            }
        }

        // هذه الدالة سنستخدمها لاحقاً لإرسال الأوامر من الواجهة
        public async void ExecuteScript(string script)
        {
            if (MapWebView != null && MapWebView.CoreWebView2 != null)
            {
                await MapWebView.ExecuteScriptAsync(script);
            }
        }
    }
}