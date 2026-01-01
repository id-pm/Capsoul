using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Lingy.UI.Controls
{
    public partial class BubbleHint : UserControl
    {
        public enum ArrowDirection
        {
            Top,
            Bottom,
            Left,
            Right
        }

        public BubbleHint()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Shows bubble at screen coordinates and orients arrow.
        /// </summary>
        public void Show(Point screenPos, ArrowDirection arrowDir, string text)
        {
            BubbleText.Text = text;

            // Apply popup position
            RootPopup.HorizontalOffset = screenPos.X;
            RootPopup.VerticalOffset = screenPos.Y;

            // Update arrow orientation & position
            UpdateArrow(arrowDir);

            RootPopup.IsOpen = true;
            AnimateOpen();
        }

        public void HideBubble()
        {
            AnimateClose();
        }

        /// <summary>
        /// Positions and rotates the arrow according to direction.
        /// </summary>
        private void UpdateArrow(ArrowDirection dir)
        {
            Bubble.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Size size = Bubble.DesiredSize;

            double arrowSize = 12;

            switch (dir)
            {
                case ArrowDirection.Bottom:
                    Arrow.Points = new PointCollection
                    {
                        new Point(0,0),
                        new Point(14,0),
                        new Point(7,-8)
                    };
                    Arrow.RenderTransform = null;
                    Arrow.Margin = new Thickness(size.Width / 2 - 7, -8, 0, 0);
                    break;

                case ArrowDirection.Top:
                    Arrow.Points = new PointCollection
                    {
                        new Point(0,8),
                        new Point(14,8),
                        new Point(7,0)
                    };
                    Arrow.RenderTransform = null;
                    Arrow.Margin = new Thickness(size.Width / 2 - 7, size.Height, 0, 0);
                    break;

                case ArrowDirection.Left:
                    Arrow.Points = new PointCollection
                    {
                        new Point(8,0),
                        new Point(8,14),
                        new Point(0,7)
                    };
                    Arrow.RenderTransform = null;
                    Arrow.Margin = new Thickness(size.Width, size.Height / 2 - 7, 0, 0);
                    break;

                case ArrowDirection.Right:
                    Arrow.Points = new PointCollection
                    {
                        new Point(0,0),
                        new Point(8,7),
                        new Point(0,14)
                    };
                    Arrow.RenderTransform = null;
                    Arrow.Margin = new Thickness(-8, size.Height / 2 - 7, 0, 0);
                    break;
            }
        }

        private void AnimateOpen()
        {
            DoubleAnimation scaleAnim = new DoubleAnimation(0.8, 1, TimeSpan.FromMilliseconds(140))
            { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };

            DoubleAnimation opacityAnim = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(140));

            ScaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            ScaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            Bubble.BeginAnimation(UIElement.OpacityProperty, opacityAnim);
            Arrow.BeginAnimation(UIElement.OpacityProperty, opacityAnim);
        }

        private void AnimateClose()
        {
            DoubleAnimation scaleAnim = new DoubleAnimation(1, 0.8, TimeSpan.FromMilliseconds(120))
            { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } };

            DoubleAnimation opacityAnim = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(120));

            scaleAnim.Completed += (s, e) => RootPopup.IsOpen = false;

            ScaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            ScaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            Bubble.BeginAnimation(UIElement.OpacityProperty, opacityAnim);
            Arrow.BeginAnimation(UIElement.OpacityProperty, opacityAnim);
        }
    }
}
