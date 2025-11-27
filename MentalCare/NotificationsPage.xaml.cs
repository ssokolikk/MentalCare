using System.Windows;
using System.Windows.Controls;

namespace MentalCare
{
    public partial class NotificationsPage : Page
    {
        public NotificationsPage()
        {
            InitializeComponent();
        }

        private void BreakReminder_Click(object sender, RoutedEventArgs e)
        {
            NotificationResult.Text = "✅ Напоминание: Сделай перерыв через 1 час";
        }

        private void BreathingReminder_Click(object sender, RoutedEventArgs e)
        {
            NotificationResult.Text = "✅ Напоминание: Дыхательная практика через 30 мин";
        }

        private void WaterReminder_Click(object sender, RoutedEventArgs e)
        {
            NotificationResult.Text = "✅ Напоминание: Выпей воды сейчас!";
        }
    }
}