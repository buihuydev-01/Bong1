using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace SoccerMatchesApp
{
    public partial class MainWindow : Window
    {
        private readonly MatchService _matchService;
        private ObservableCollection<MatchInfo> _matches;

        public MainWindow()
        {
            InitializeComponent();
            _matchService = new MatchService();
            _matches = new ObservableCollection<MatchInfo>();
            dgMatches.ItemsSource = _matches;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadMatches();
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadMatches();
        }

        private async System.Threading.Tasks.Task LoadMatches()
        {
            try
            {
                btnRefresh.IsEnabled = false;
                txtStatus.Text = "Đang tải dữ liệu...";
                txtFooter.Text = "Đang kết nối đến server...";
                _matches.Clear();

                var matches = await _matchService.GetNonLiveMatchesAsync();
                
                int rowNumber = 1;
                foreach (var match in matches)
                {
                    match.RowNumber = rowNumber++;
                    _matches.Add(match);
                }

                txtStatus.Text = $"Đã tải xong - {_matches.Count} trận";
                txtCount.Text = $"Tổng: {_matches.Count} trận";
                txtFooter.Text = $"Cập nhật lúc: {DateTime.Now:HH:mm:ss dd/MM/yyyy} - Tổng: {_matches.Count} trận đấu";
            }
            catch (Exception ex)
            {
                txtStatus.Text = "Lỗi!";
                txtFooter.Text = $"Lỗi: {ex.Message}";
                MessageBox.Show($"Không thể tải dữ liệu:\n{ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnRefresh.IsEnabled = true;
            }
        }
    }
}
