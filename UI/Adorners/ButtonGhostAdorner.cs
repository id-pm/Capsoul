using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lingy.UI.Adorners
{
    public class DebugAdorner : Adorner
    {
        private Rectangle _rect;

        public DebugAdorner(UIElement adorned)
            : base(adorned)
        {
            _rect = new Rectangle
            {
                Width = 100,
                Height = 100,
                Fill = Brushes.Red,
                Opacity = 0.5
            };
            AddVisualChild(_rect);
        }

        protected override int VisualChildrenCount => 1;
        protected override Visual GetVisualChild(int index) => _rect;

        protected override Size ArrangeOverride(Size finalSize)
        {
            _rect.Arrange(new Rect(0, 0, 100, 100));
            return finalSize;
        }
    }

    public class ButtonGhostAdorner : Adorner
    {
        private readonly Button _ghostButton;

        public ButtonGhostAdorner(UIElement adornedElement, Style buttonStyle)
            : base(adornedElement)
        {
            _ghostButton = new Button
            {
                Opacity = 0.4,
                Content = "+",
                Width = 80,
                Height = 30,
                Style = buttonStyle
            };

            AddVisualChild(_ghostButton);
            IsHitTestVisible = true;
        }

        protected override int VisualChildrenCount => 1;

        protected override Visual GetVisualChild(int index) => _ghostButton;

        protected override Size MeasureOverride(Size constraint)
        {
            _ghostButton.Measure(constraint);
            return constraint;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double x = finalSize.Width - _ghostButton.DesiredSize.Width - 10;
            double y = finalSize.Height / 2 - _ghostButton.DesiredSize.Height / 2;

            _ghostButton.Arrange(new Rect(new Point(x, y), _ghostButton.DesiredSize));

            return finalSize;
        }
    }
}
