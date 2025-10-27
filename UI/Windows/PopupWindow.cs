using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;

namespace Lingy
{
    /// <summary>
    /// Interaction logic for PopupWindow.xaml
    /// </summary>
    public partial class PopupWindow : CWindow
    {
        private TextBlock _textBlock;
        private DispatcherTimer _timer;
        private Border border;
        public PopupWindow()
        {
            border = new Border
            {
                Background = Brushes.White,
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.Red,
                CornerRadius = new CornerRadius(5),
                Width = this.Width,
                Height = this.Height
            };

            _textBlock = new TextBlock
            {
                Text = "",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
            };

            border.Child = _textBlock;
            Content = border;
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(20) // ~50 FPS
            };
            _timer.Tick += Timer_Tick!;
        }

        public void SetText(string text, string lang = null!)
        {
            _textBlock.Inlines.Clear();
            if (!string.IsNullOrEmpty(lang))
            {
                _textBlock.Inlines.Add(new Run($"[{lang.ToUpper()}] ") { Foreground = Brushes.Gray });
            }
            _textBlock.Inlines.Add(new Run(text) { Foreground = Brushes.Black });
            _textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Size size = _textBlock.DesiredSize;
            border.Width = size.Width + 20;
            border.Height = size.Height + 5;
            Width = border.Width + 5;
            Height = border.Height + 5;
        }

        public void ShowPopup()
        {
            Show();
            _timer.Start();
        }

        public void HidePopup()
        {
            _timer.Stop();
            Hide();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            SetPositionNearCursor();
        }

    }
}
