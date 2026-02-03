using System.Windows;

namespace Capsoul
{
    public sealed class OverlayHole
    {
        public FrameworkElement Target { get; }
        public Thickness Padding { get; }
        public double CornerRadius { get; }

        public OverlayHole(FrameworkElement target,Thickness? padding = null, double cornerRadius = 6)
        {
            Target = target;
            Padding = padding ?? new Thickness(6);
            CornerRadius = cornerRadius;
        }

        public Rect CalculateRect(FrameworkElement root)
        {
            if (!Target.IsVisible || Target.ActualWidth <= 0 || Target.ActualHeight <= 0)
                return Rect.Empty;

            Point pos = Target
                .TransformToAncestor(root)
                .Transform(new Point(0, 0));

            return new Rect(
                pos.X - Padding.Left,
                pos.Y - Padding.Top,
                Target.ActualWidth + Padding.Left + Padding.Right,
                Target.ActualHeight + Padding.Top + Padding.Bottom
            );
        }
    }

}
