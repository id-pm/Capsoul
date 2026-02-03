using Capsoul.Models;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Capsoul
{
    /// <summary>
    /// Interaction logic for PopupWindow.xaml
    /// </summary>
    public partial class PopupWindow : CWindow
    {
        private readonly TextBlock _textBlock;
        private readonly Border _border;
        public PopupWindow(bool inCenter = false)
        {
            if (inCenter)
                PositionMode = WindowPositionMode.CenterScreen;
            else
                PositionMode = AppState.Instance.TranslitDisplayMode;
            AppState.Instance.PropertyChanged += Instance_PropertyChanged;
            _textBlock = new TextBlock
            {
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };

            _border = new Border
            {
                Background = Brushes.White,
                BorderBrush = Brushes.Red,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Child = _textBlock
            };

            Content = _border;
            var scaleTransform = new ScaleTransform(AppState.Instance.ZoomTranslit, AppState.Instance.ZoomTranslit);
            _border.LayoutTransform = scaleTransform;
        }

        private void Instance_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AppState.Instance.TranslitDisplayMode))
            {
                PositionMode = AppState.Instance.TranslitDisplayMode;
            }
            if(e.PropertyName == nameof(AppState.Instance.ZoomTranslit))
            {
                _border.LayoutTransform = new ScaleTransform(AppState.Instance.ZoomTranslit, AppState.Instance.ZoomTranslit);
            }

        }

        public void SetText(string text, string lang = null)
        {
            _textBlock.Inlines.Clear();
            if (!string.IsNullOrEmpty(lang))
                _textBlock.Inlines.Add(new Run($"[{lang.ToUpper()}] ") { Foreground = Brushes.Gray });

            _textBlock.Inlines.Add(new Run(text));

            _textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double w = _textBlock.DesiredSize.Width + 20;
            double h = _textBlock.DesiredSize.Height + 5;

            _border.Width = w;
            _border.Height = h;

            Width = w + 5;
            Height = h + 5;
        }
    }
}
