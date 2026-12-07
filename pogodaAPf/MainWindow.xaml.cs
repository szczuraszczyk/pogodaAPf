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
        private readonly string WarszawaUrl = "https://api.open-meteo.com/v1/forecast?latitude=52.2298&longitude=21.0118&current=temperature_2m,relative_humidity_2m";
        private readonly string KrakowUrl = "https://api.open-meteo.com/v1/forecast?latitude=50.0614&longitude=19.9366&current=temperature_2m,relative_humidity_2m";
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

        private async Task LoadWeatherAsync(string url, Button clickedButton, int i)
        {
            Stopwatch stopwatch = Stopwatch.StartNew(); // musi tu być, zaczyna liczyc
            StatusPobieraniaText.Text = "Pobieram...";
            clickedButton.IsEnabled = false; // wyłącza przycisk
            string json = await _httpClient.GetStringAsync(url); // pobiera dane 
            PogodaText.Text = json; // wyswietla
            long milisekundy = stopwatch.ElapsedMilliseconds; 
            double sekundy = milisekundy / 1000.0;
            StatusPobieraniaText.Text = $"Pobrano o {DateTime.Now:HH:mm:ss} w {sekundy} ms";
            clickedButton.IsEnabled = true; // włacza przycisk
        }

    }
}
