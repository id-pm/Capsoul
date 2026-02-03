using System;
using System.Windows;
using System.Windows.Controls;

namespace Capsoul.Tutorial
{
    /// <summary>
    /// Interaction logic for TutorialPanel.xaml
    /// </summary>
    public partial class TutorialPanel : UserControl
    {
        public static readonly DependencyProperty TextProperty =
                    DependencyProperty.Register(
                        nameof(Text),
                        typeof(string),
                        typeof(TutorialPanel),
                        new PropertyMetadata(string.Empty));

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public event Action PrevRequested;
        public event Action NextRequested;
        public event Action CloseRequested;

        public TutorialPanel()
        {
            InitializeComponent();
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
            => PrevRequested?.Invoke();

        private void Next_Click(object sender, RoutedEventArgs e)
            => NextRequested?.Invoke();

        private void Close_Click(object sender, RoutedEventArgs e)
            => CloseRequested?.Invoke();
    }
}
