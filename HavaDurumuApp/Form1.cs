using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Newtonsoft.Json;

namespace WeatherMapApp
{
    public partial class Form1 : Form
    {
        private const string ApiKey = "980b542764bf0b1d6c9082af254f35dc";
        private GMapControl gMap = new GMapControl();
        private GMapOverlay markerOverlay = new GMapOverlay("markers");
        private Point _mouseDownPos;
        private bool _isDraggingMap = false;

        public Form1()
        {
            InitializeComponent();
            SetupMap();
            InitializeCityButtons();
        }

        private void SetupMap()
        {
            // GMap.NET .NET 8 ve yeni sürümlerde internet erişimi için bu modun ayarlanması kritiktir.
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            
            // Bazı harita sağlayıcıları User-Agent başlığı olmadan tile göndermeyi reddedebilir.
            GMapProvider.UserAgent = "HavaDurumuApp_GMap_Client";

            gMap.Dock = DockStyle.Fill;
            pnlMapContainer.Controls.Add(gMap);

            // Harita ayarları
            gMap.MapProvider = GMapProviders.OpenStreetMap;
            gMap.Position = new PointLatLng(39.9334, 32.8597); // Türkiye merkezi
            gMap.MinZoom = 3;
            gMap.MaxZoom = 18;
            gMap.Zoom = 6;
            gMap.DragButton = MouseButtons.Left;
            gMap.ShowCenter = false;

            gMap.Overlays.Add(markerOverlay);

            // Sürükleme ve tıklama ayrımı için olaylar
            gMap.MouseDown += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    _mouseDownPos = e.Location;
                    _isDraggingMap = false;
                }
            };

            gMap.MouseMove += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    // 5 piksellik bir tolerans ile sürükleme kontrolü
                    if (Math.Abs(e.X - _mouseDownPos.X) > 5 || Math.Abs(e.Y - _mouseDownPos.Y) > 5)
                    {
                        _isDraggingMap = true;
                    }
                }
            };

            gMap.MouseUp += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left && !_isDraggingMap)
                {
                    // Sürükleme yapılmadıysa tıklanan yerin koordinatlarını al
                    PointLatLng point = gMap.FromLocalToLatLng(e.X, e.Y);
                    _ = GetWeatherAsync(point.Lat, point.Lng, "Seçili Konum");
                }
            };
        }

        private async Task GetWeatherAsync(double lat, double lon, string title)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "WeatherApp");
                    string url = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&appid={ApiKey}&units=metric&lang=tr";
                    var response = await client.GetStringAsync(url);
                    dynamic data = JsonConvert.DeserializeObject(response)!;

                    UpdateUI(data, title);
                    AddMarker(lat, lon);

                    // Haritayı oraya kaydır
                    gMap.Position = new PointLatLng(lat, lon);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri alınamadı: " + ex.Message);
            }
        }

        private void UpdateUI(dynamic data, string title)
        {
            double temp = (double)data.main.temp;
            lblCity.Text = title;
            lblTemp.Text = string.Format("{0:N1}°C", temp);
            lblRealFeel.Text = string.Format("Hissedilen: {0:N1}°C", (double)data.main.feels_like);
            lblDesc.Text = data.weather[0].description.ToString().ToUpper();
            lblHumidity.Text = string.Format("Nem: %{0}", data.main.humidity);
            lblWind.Text = string.Format("Rüzgar: {0} m/s", data.wind.speed);

            // Sıcaklığa göre sağ panelin arka plan rengini değiştir
            if (temp <= 0) pnlDetails.BackColor = Color.PowderBlue;
            else if (temp <= 15) pnlDetails.BackColor = Color.LightSkyBlue;
            else if (temp <= 25) pnlDetails.BackColor = Color.LightGreen;
            else if (temp <= 35) pnlDetails.BackColor = Color.Khaki;
            else pnlDetails.BackColor = Color.Tomato;
        }

        private void AddMarker(double lat, double lon)
        {
            markerOverlay.Markers.Clear();
            var marker = new GMarkerGoogle(new PointLatLng(lat, lon), GMarkerGoogleType.red_dot);
            markerOverlay.Markers.Add(marker);
        }

        private void InitializeCityButtons()
        {
            pnlCities.Controls.Clear();
            string[] names = { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya", "Adana", "Gaziantep", "Konya", "Trabzon", "Samsun", "Erzurum", "Diyarbakır", "Mersin", "Kayseri", "Eskişehir", "Van", "Denizli", "Sivas", "Malatya", "Manisa" };
            double[] lats = { 41.0082, 39.9334, 38.4237, 40.1826, 36.8969, 36.9914, 37.0662, 37.8714, 41.0027, 41.2867, 39.9043, 37.9144, 36.8121, 38.7205, 39.7767, 38.4891, 37.7765, 39.7477, 38.3552, 38.6191 };
            double[] lons = { 28.9784, 32.8597, 27.1428, 29.0665, 30.7133, 35.3308, 37.3833, 32.4846, 39.7168, 36.33, 41.2679, 40.2110, 34.6415, 35.4826, 30.5206, 43.3833, 29.0864, 37.0179, 38.3093, 27.4289 };

            for (int i = names.Length - 1; i >= 0; i--)
            {
                Button btn = new Button();
                btn.Text = names[i];
                btn.Dock = DockStyle.Top;
                btn.Height = 35;
                btn.BackColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;

                double lt = lats[i];
                double ln = lons[i];
                string cityName = names[i];

                btn.Click += async (s, e) =>
                {
                    await GetWeatherAsync(lt, ln, cityName);
                    gMap.Zoom = 10;
                };
                pnlCities.Controls.Add(btn);
            }
        }
    }
}