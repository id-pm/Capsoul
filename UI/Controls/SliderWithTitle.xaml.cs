using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Lingy.UI.Controls
{
    /// <summary>
    /// Interaction logic for SliderWithTitle.xaml
    /// </summary>
    public partial class SliderWithTitle : UserControl
    {
        public static readonly DependencyProperty SliderValueProperty =
       DependencyProperty.Register("SliderValue", typeof(double), typeof(SliderWithTitle), 
           new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public double SliderValue
        {
            get => (double)GetValue(SliderValueProperty);
            set => SetValue(SliderValueProperty, value);
        }
        public double MinValue
        {
            get => (double)GetValue(MinValueProperty);
            set => SetValue(MinValueProperty, value);
        }
        
        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register(nameof(MinValue), typeof(double), typeof(SliderWithTitle),
                new PropertyMetadata(double.NaN));
        public double MaxValue
        {
            get => (double)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }
        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(nameof(MaxValue), typeof(double), typeof(SliderWithTitle),
                new PropertyMetadata(double.NaN));
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }
        public static readonly DependencyProperty TextProperty = 
            DependencyProperty.Register(nameof(Text), typeof(string), typeof(SliderWithTitle), 
                new PropertyMetadata(""));
        public Orientation StackOrientation
        {
            get => (Orientation)GetValue(StackOrientationProperty);
            set => SetValue(StackOrientationProperty, value);
        }

        public static readonly DependencyProperty StackOrientationProperty =
           DependencyProperty.Register(nameof(StackOrientation), typeof(Orientation), typeof(SliderWithTitle), new PropertyMetadata(Orientation.Vertical, OnOrientationChanged));

        public event RoutedPropertyChangedEventHandler<double> ValueChanged;
        public event DragStartedEventHandler DragStarted;
        public event DragCompletedEventHandler DragCompleted;

        private static void OnOrientationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SliderWithTitle control)
            {
                control.UpdateLayoutForOrientation();
            }
        }
        private void UpdateLayoutForOrientation()
        {
            if (StackOrientation == Orientation.Vertical)
            {
                Grid.SetRow(TitleTextBlock, 0);
                Grid.SetColumn(TitleTextBlock, 0);
                Grid.SetColumnSpan(TitleTextBlock, 2);

                Grid.SetRow(Slider, 1);
                Grid.SetColumn(Slider, 0);
                Grid.SetColumnSpan(Slider, 2);

                RootGrid.RowDefinitions[0].Height = GridLength.Auto;
                RootGrid.RowDefinitions[1].Height = new GridLength(1, GridUnitType.Star);
                RootGrid.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
                RootGrid.ColumnDefinitions[1].Width = new GridLength(0);
            }
            else
            {

                Grid.SetRow(TitleTextBlock, 0);
                Grid.SetColumn(TitleTextBlock, 0);
                Grid.SetRowSpan(TitleTextBlock, 1);

                Grid.SetRow(Slider, 0);
                Grid.SetColumn(Slider, 1);
                Grid.SetRowSpan(Slider, 1);

                RootGrid.RowDefinitions[0].Height = new GridLength(1, GridUnitType.Star);
                RootGrid.RowDefinitions[1].Height = new GridLength(0);
                RootGrid.ColumnDefinitions[0].Width = GridLength.Auto;
                RootGrid.ColumnDefinitions[1].Width = new GridLength(1, GridUnitType.Star);
            }
        }
        private void SliderWithTitle_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateLayoutForOrientation();
        }
        public SliderWithTitle()
        {
            InitializeComponent();
            Slider.PreviewMouseLeftButtonUp += (s, e) =>
            {
                AppState.Instance.SaveSettings();
            };

            this.Loaded += SliderWithTitle_Loaded;
            Slider.ValueChanged += (s, e) => ValueChanged?.Invoke(this, e);
            Slider.AddHandler(System.Windows.Controls.Primitives.Thumb.DragStartedEvent,
                new DragStartedEventHandler((s, e) => DragStarted?.Invoke(this, e)));

            Slider.AddHandler(System.Windows.Controls.Primitives.Thumb.DragCompletedEvent,
                new DragCompletedEventHandler((s, e) => DragCompleted?.Invoke(this, e)));
        }
    }
}
