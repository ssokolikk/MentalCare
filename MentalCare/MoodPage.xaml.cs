using System.Windows;
using System.Windows.Controls;

namespace MentalCare
{
    public partial class MoodPage : Page
    {
        public MoodPage()
        {
            InitializeComponent();
        }

        private void SadButton_Click(object sender, RoutedEventArgs e)
        {
            MoodResult.Text = "Записали: 😢 Плохое настроение";
        }

        private void NeutralButton_Click(object sender, RoutedEventArgs e)
        {
            MoodResult.Text = "Записали: 😐 Нормальное настроение";
        }

        private void HappyButton_Click(object sender, RoutedEventArgs e)
        {
            MoodResult.Text = "Записали: 😊 Хорошее настроение";
        }

        private void GreatButton_Click(object sender, RoutedEventArgs e)
        {
            MoodResult.Text = "Записали: 🤩 Отличное настроение!";
        }
    }
}