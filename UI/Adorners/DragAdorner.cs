using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace Capsoul.UI.Adorners
{
    internal class DragAdorner : Adorner
    {
        private readonly Pen _borderPen;
        private readonly VisualCollection _visuals;
        public DragAdorner(UIElement adornedElement) : base(adornedElement)
        {
            _visuals = new VisualCollection(this);
            _borderPen = new Pen(Brushes.DodgerBlue, 2)
            {
                DashStyle = DashStyles.Dash
            };
        }

        protected override int VisualChildrenCount => _visuals.Count;

        protected override Visual GetVisualChild(int index) => _visuals[index];

        protected override void OnRender(DrawingContext dc)
        {
            Rect rect = new(AdornedElement.RenderSize);
            var brush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255));
            dc.DrawRoundedRectangle(
                brush,
                _borderPen,
                rect,
                6, 6
            );
        }
    }
}
