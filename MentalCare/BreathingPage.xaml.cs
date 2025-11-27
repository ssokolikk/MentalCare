using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace MentalCare
{
    public partial class BreathingPage : Page
    {
        private Storyboard breathingAnimation;

        public BreathingPage()
        {
            InitializeComponent();
            CreateBreathingAnimation();
        }

        private void CreateBreathingAnimation()
        {
            breathingAnimation = new Storyboard();

            DoubleAnimation scaleX = new DoubleAnimation();
            scaleX.From = 1.0;
            scaleX.To = 1.5;
            scaleX.Duration = new Duration(System.TimeSpan.FromSeconds(4));
            scaleX.AutoReverse = true;
            scaleX.RepeatBehavior = RepeatBehavior.Forever;

            DoubleAnimation scaleY = new DoubleAnimation();
            scaleY.From = 1.0;
            scaleY.To = 1.5;
            scaleY.Duration = new Duration(System.TimeSpan.FromSeconds(4));
            scaleY.AutoReverse = true;
            scaleY.RepeatBehavior = RepeatBehavior.Forever;

            Storyboard.SetTarget(scaleX, BreathCircle);
            Storyboard.SetTargetProperty(scaleX, new System.Windows.PropertyPath("RenderTransform.ScaleX"));
            Storyboard.SetTarget(scaleY, BreathCircle);
            Storyboard.SetTargetProperty(scaleY, new System.Windows.PropertyPath("RenderTransform.ScaleY"));

            breathingAnimation.Children.Add(scaleX);
            breathingAnimation.Children.Add(scaleY);

            BreathCircle.RenderTransform = new System.Windows.Media.ScaleTransform();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            breathingAnimation.Begin();
            InstructionText.Text = "Вдох... выдох...";
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            breathingAnimation.Stop();
            InstructionText.Text = "Практика завершена";
        }
    }
}