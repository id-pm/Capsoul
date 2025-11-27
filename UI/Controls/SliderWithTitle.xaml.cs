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

        public event RoutedPropertyChangedEventHandler<double> ValueChanged;
        public event DragStartedEventHandler DragStarted;
        public event DragCompletedEventHandler DragCompleted;

        public SliderWithTitle()
        {
            InitializeComponent();
            Slider.PreviewMouseLeftButtonUp += (s, e) =>
            {
                AppState.Instance.SaveSettings();
            };

            Slider.ValueChanged += (s, e) => ValueChanged?.Invoke(this, e);
            Slider.AddHandler(System.Windows.Controls.Primitives.Thumb.DragStartedEvent,
                new DragStartedEventHandler((s, e) => DragStarted?.Invoke(this, e)));

            Slider.AddHandler(System.Windows.Controls.Primitives.Thumb.DragCompletedEvent,
                new DragCompletedEventHandler((s, e) => DragCompleted?.Invoke(this, e)));
        }
    }
}
