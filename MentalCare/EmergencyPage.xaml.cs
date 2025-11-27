using System.Windows;
using System.Windows.Controls;

namespace MentalCare
{
    public partial class EmergencyPage : Page
    {
        public EmergencyPage()
        {
            InitializeComponent();
        }

        private void TechniqueButton_Click(object sender, RoutedEventArgs e)
        {
            HelpText.Text = "5-4-3-2-1 техника:\n\nНазови:\n5 вещей, которые видишь\n4 вещи, которые ощущаешь\n3 звука, которые слышишь\n2 запаха, которые чувствуешь\n1 вещь, которую можешь попробовать";
        }

        private void SquareBreathing_Click(object sender, RoutedEventArgs e)
        {
            HelpText.Text = "Квадратное дыхание:\n\nВдох - 4 секунды\nЗадержка - 4 секунды\nВыдох - 4 секунды\nПауза - 4 секунды\nПовтори 5 раз";
        }

        private void ContactsButton_Click(object sender, RoutedEventArgs e)
        {
            HelpText.Text = "Экстренные контакты:\n\nТелефон доверия: 8-800-2000-122\nПсихологическая помощь: 8-495-989-50-50\nСкорая помощь: 103";
        }
    }
}