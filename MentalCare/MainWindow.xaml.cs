using System.Windows;
using System.Windows.Controls;

namespace MentalCare
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowBreathingPage();
        }

        private void BreathingButton_Click(object sender, RoutedEventArgs e)
        {
            ShowBreathingPage();
        }

        private void MoodButton_Click(object sender, RoutedEventArgs e)
        {
            ShowMoodPage();
        }

        private void NotificationsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowNotificationsPage();
        }

        private void EmergencyButton_Click(object sender, RoutedEventArgs e)
        {
            ShowEmergencyPage();
        }

        private void ShowBreathingPage()
        {
            var page = new BreathingPage();
            MainFrame.Navigate(page);
        }

        private void ShowMoodPage()
        {
            var page = new MoodPage();
            MainFrame.Navigate(page);
        }

        private void ShowNotificationsPage()
        {
            var page = new NotificationsPage();
            MainFrame.Navigate(page);
        }

        private void ShowEmergencyPage()
        {
            var page = new EmergencyPage();
            MainFrame.Navigate(page);
        }
    }
}