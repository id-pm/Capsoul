using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lingy.UI.Controls
{
    public partial class OverlayHoleControl : UserControl
    {
        public OverlayHoleControl()
        {
            InitializeComponent();
            Loaded += (s, e) => UpdateMask();
            SizeChanged += (s, e) => UpdateMask();
        }

        // -----------------------------
        // FrameworkElement to highlight
        // -----------------------------
        public FrameworkElement HoleElement
        {
            get => (FrameworkElement)GetValue(HoleElementProperty);
            set => SetValue(HoleElementProperty, value);
        }

        public static readonly DependencyProperty HoleElementProperty =
            DependencyProperty.Register(nameof(HoleElement),
                typeof(FrameworkElement),
                typeof(OverlayHoleControl),
                new PropertyMetadata(null, (d, e) =>
                {
                    if (e.OldValue is FrameworkElement oldEl)
                        oldEl.SizeChanged -= ((OverlayHoleControl)d).OnHoleElementChanged;

                    if (e.NewValue is FrameworkElement newEl)
                        newEl.SizeChanged += ((OverlayHoleControl)d).OnHoleElementChanged;

                    ((OverlayHoleControl)d).UpdateMask();
                }));

        private void OnHoleElementChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateMask();
        }

        // -----------------------------
        // Main mask update
        // -----------------------------
        private void UpdateMask()
        {
            if (ActualWidth <= 0 || ActualHeight <= 0)
                return;

            var screenRect = new RectangleGeometry(new Rect(0, 0, ActualWidth, ActualHeight));

            if (HoleElement == null)
            {
                MaskPath.Data = screenRect;
                return;
            }

            var window = Window.GetWindow(this);
            if (window == null)
            {
                MaskPath.Data = screenRect;
                return;
            }

            // Convert Element -> Window coordinates
            Point p = HoleElement.TransformToAncestor(window).Transform(new Point(0, 0));
            var rect = new Rect(p.X, p.Y, HoleElement.ActualWidth, HoleElement.ActualHeight);

            Geometry hole = new RectangleGeometry(rect);

            MaskPath.Data = new CombinedGeometry(
                GeometryCombineMode.Exclude,
                screenRect,
                hole
            );
        }
    }
}
