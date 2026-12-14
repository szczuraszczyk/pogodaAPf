using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace pogodaAPf
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _httpClient = new();
        private readonly string WarszawaUrl = "https://api.open-meteo.com/v1/forecast?latitude=52.2298&longitude=21.0118&current=temperature_2m,wind_speed_10m,weather_code";
        private readonly string KrakowUrl = "https://api.open-meteo.com/v1/forecast?latitude=50.0614&longitude=19.9366&current=temperature_2m,wind_speed_10m,weather_code";
        public MainWindow()
        {
            InitializeComponent();

            DispatcherTimer timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            timer.Tick += timer_Tick;
            timer.Start();
        }

        void timer_Tick(object sender, EventArgs e)
        {
            BlockGodzina.Text = DateTime.Now.ToString("HH:mm:ss");
            DateBlock.Text = DateTime.Now.ToString("dddd, d MMMM yyyy");
            BlockGodzinaTokio.Text = DateTime.Now.AddHours(8).ToString("HH:mm:ss");

        }

        private async void Pogoda_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton == PogodaWarszawa)
            {
                await LoadWeatherAsync(WarszawaUrl, clickedButton, 0);
            }
            else if (clickedButton == PogodaKrakow)
            {
                await LoadWeatherAsync(KrakowUrl, clickedButton, 0);
            }
        }

        public string Pogoda_WeatherCode(OpenMetoeResponse dane)
        {
            if (dane.Current.WeatherCode == 0)
            {
                return "Pogoda: Czyste niebo";

            }
            else if (dane.Current.WeatherCode == 1 || dane.Current.WeatherCode == 2 || dane.Current.WeatherCode == 3)
            {
                return "Zachmurzenie";
            }
            else if (dane.Current.WeatherCode == 45 || dane.Current.WeatherCode == 48)
            {
                return "Mgła";
            }
            else if (dane.Current.WeatherCode >= 61 && dane.Current.WeatherCode <= 67)
            {
                return "Deszcz";
            }
            else if (dane.Current.WeatherCode >= 71 && dane.Current.WeatherCode <= 75)
            {
                return "Śnieg";
            }
            else if (dane.Current.WeatherCode == 95)
            {
                return "Burza";
            } 
            else 
            {
                return "Nieznana pogoda";
            }
        }

        private async Task LoadWeatherAsync(string url, Button clickedButton, int i)
        {
            Stopwatch stopwatch = Stopwatch.StartNew(); // musi tu być, zaczyna liczyc
            StatusPobieraniaText.Text = "Pobieram...";
            clickedButton.IsEnabled = false; // wyłącza przycisk
            string json = await _httpClient.GetStringAsync(url); // pobiera dane 

            var dane = JsonSerializer.Deserialize<OpenMetoeResponse>(json);

            PogodaText.Text = "\n" + (clickedButton == PogodaWarszawa ? "Warszawa" : "Kraków") +
                "\n" + dane.Current.Temperature.ToString("F1") + 
                " " + dane.CurrentUnits.Temperature +
                "\n" + dane.Current.WindSpeed.ToString("F1") +
                " " + dane.CurrentUnits.WindSpeed; // wyswietla

            long milisekundy = stopwatch.ElapsedMilliseconds; 
            double sekundy = milisekundy / 1000.0;
            StatusPobieraniaText.Text = $"Pobrano o {DateTime.Now:HH:mm:ss} w {sekundy} ms";
            clickedButton.IsEnabled = true; // włacza przycisk
        } 
    }
}
