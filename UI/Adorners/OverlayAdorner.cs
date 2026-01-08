using Lingy.Models;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Lingy.UI.Adorners
{
    public enum TutorialPanelPlacement
    {
        Top,
        Bottom,
        Left,
        Right
    }

    public class OverlayAdorner : Adorner
    {
        private readonly FrameworkElement _root;
        private FrameworkElement _target;

        private readonly Brush _overlayBrush;

        private readonly VisualCollection _visuals;
        private readonly Border _panel;
        private readonly TextBlock _textBlock;

        private bool _isActive;
        private bool _isAnimated = true;
        private Point? _lastPanelPosition;

        public event Action NextRequested;
        public event Action PrevRequested;
        public event Action CloseRequested;

        public OverlayAdorner(FrameworkElement adornedElement)
            : base(adornedElement)
        {
            _root = adornedElement;

            IsHitTestVisible = true;

            _overlayBrush = new SolidColorBrush(Color.FromArgb(200, 0, 0, 0));

            NextRequested += UpdateAnimationState;
            PrevRequested += UpdateAnimationState;

            _root.SizeChanged += (s, e) =>
            {
                InvalidateVisual();
                InvalidateArrange();
            };

            _visuals = new VisualCollection(this);

            _panel = CreatePanel(out _textBlock);
            _visuals.Add(_panel);
        }

        private void UpdateAnimationState()
        {
            _isAnimated = true;
        }

        private void AttachTargetHandlers(FrameworkElement target)
        {
            target.SizeChanged += OnTargetSizeChanged;
            target.IsVisibleChanged += OnTargetVisibilityChanged;
        }

        private void DetachTargetHandlers(FrameworkElement target)
        {
            target.SizeChanged -= OnTargetSizeChanged;
            target.IsVisibleChanged -= OnTargetVisibilityChanged;
        }

        private void OnTargetSizeChanged(object sender, SizeChangedEventArgs e)
        {
            InvalidateVisual();
            InvalidateArrange();
        }

        private void OnTargetVisibilityChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            InvalidateVisual();
            InvalidateArrange();
        }

        public void Show()
        {
            if (_isActive)
                return;

            _isActive = true;

            IsHitTestVisible = true;

            InvalidateVisual();
            InvalidateArrange();
        }

        public void Hide()
        {
            if (!_isActive)
                return;

            _isActive = false;

            IsHitTestVisible = false;

            InvalidateVisual();
            InvalidateArrange();
        }
        // =========================
        // PUBLIC API
        // =========================

        public void ShowStep(TutorialStep step)
        {
            if (_target != null)
                DetachTargetHandlers(_target);

            _target = step.Targets[0];
            _textBlock.Text = step.Text;

            if (_target != null)
                AttachTargetHandlers(_target);

            InvalidateVisual();
            InvalidateArrange();
        }

        // =========================
        // MASK
        // =========================

        protected override void OnRender(DrawingContext dc)
        {
            if (!_isActive)
                return;

            base.OnRender(dc);

            var fullRect = new RectangleGeometry(
                new Rect(0, 0, _root.ActualWidth, _root.ActualHeight)
            );

            Geometry geometry = fullRect;

            if (_target != null && _target.IsVisible)
            {
                Point pos = _target.TransformToAncestor(_root)
                                   .Transform(new Point(0, 0));

                var hole = new RectangleGeometry(
                    new Rect(
                        pos.X - 4,
                        pos.Y - 4,
                        _target.ActualWidth + 8,
                        _target.ActualHeight + 8
                    ),
                    6, 6
                );

                geometry = new CombinedGeometry(
                    GeometryCombineMode.Exclude,
                    fullRect,
                    hole
                );
            }

            dc.DrawGeometry(_overlayBrush, null, geometry);
        }

        // =========================
        // PANEL
        // =========================

        private Border CreatePanel(out TextBlock text)
        {
            text = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 260,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var prev = new Button { Content = "<", Width = 70, Margin = new Thickness(4) };
            var close = new Button { Content = "X", Width = 70, Margin = new Thickness(4) };
            var next = new Button { Content = ">", Width = 70, Margin = new Thickness(4) };
            
            prev.Click += (s, e) => PrevRequested?.Invoke();
            close.Click += (s, e) => CloseRequested?.Invoke();
            next.Click += (s, e) => NextRequested?.Invoke();
            
            close.Click += Close_Click;

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            buttons.Children.Add(prev);
            buttons.Children.Add(close);
            buttons.Children.Add(next);

            var stack = new StackPanel();
            stack.Children.Add(text);
            stack.Children.Add(buttons);

            var transform = new TranslateTransform();

            return new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(10),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Child = stack,
                RenderTransform = transform,
                RenderTransformOrigin = new Point(0.5, 0.5),
            };
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Hide();
        }

        // =========================
        // LAYOUT + ANIMATION
        // =========================

        protected override Size MeasureOverride(Size constraint)
        {
            _panel.Measure(constraint);
            return base.MeasureOverride(constraint);
        }
        private TutorialPanelPlacement ChoosePlacement(
            Rect targetRect,
            Size panelSize,
            Size rootSize)
        {
            double topSpace = targetRect.Top;
            double bottomSpace = rootSize.Height - targetRect.Bottom;
            double leftSpace = targetRect.Left;
            double rightSpace = rootSize.Width - targetRect.Right;

            // Пріоритет: Bottom → Top → Right → Left
            if (bottomSpace >= panelSize.Height + 12)
                return TutorialPanelPlacement.Bottom;

            if (topSpace >= panelSize.Height + 12)
                return TutorialPanelPlacement.Top;

            if (rightSpace >= panelSize.Width + 12)
                return TutorialPanelPlacement.Right;

            return TutorialPanelPlacement.Left;
        }
        private Rect GetTargetRect()
        {
            if (_target == null)
                return Rect.Empty;

            Point pos = _target
                .TransformToAncestor(_root)
                .Transform(new Point(0, 0));

            return new Rect(
                pos.X,
                pos.Y,
                _target.ActualWidth,
                _target.ActualHeight
            );
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            if (!_isActive || _target == null)
            {
                _panel.Arrange(new Rect(0, 0, 0, 0));
                _lastPanelPosition = null;
                return finalSize;
            }

            Rect targetRect = GetTargetRect();
            Size panelSize = _panel.DesiredSize;

            var placement = ChoosePlacement(targetRect,panelSize,finalSize);

            Point newPos = CalculatePanelPosition(targetRect, panelSize, placement);

            newPos.X = Math.Max(8, Math.Min(newPos.X, finalSize.Width - panelSize.Width - 8));
            newPos.Y = Math.Max(8, Math.Min(newPos.Y, finalSize.Height - panelSize.Height - 8));

            // ARRANGE у фінальну позицію
            _panel.Arrange(new Rect(newPos, panelSize));

            // Анімація
            if(_isAnimated)
                AnimatePanelMovement(newPos);

            _lastPanelPosition = newPos;

            return finalSize;
        }

        private Point CalculatePanelPosition(
        Rect targetRect,
        Size panelSize,
        TutorialPanelPlacement placement)
        {
            const double margin = 12;

            return placement switch
            {
                TutorialPanelPlacement.Bottom =>
                    new Point(
                        targetRect.Left + (targetRect.Width - panelSize.Width) / 2,
                        targetRect.Bottom + margin
                    ),

                TutorialPanelPlacement.Top =>
                    new Point(
                        targetRect.Left + (targetRect.Width - panelSize.Width) / 2,
                        targetRect.Top - panelSize.Height - margin
                    ),

                TutorialPanelPlacement.Right =>
                    new Point(
                        targetRect.Right + margin,
                        targetRect.Top + (targetRect.Height - panelSize.Height) / 2
                    ),

                TutorialPanelPlacement.Left =>
                    new Point(
                        targetRect.Left - panelSize.Width - margin,
                        targetRect.Top + (targetRect.Height - panelSize.Height) / 2
                    ),

                _ => new Point()
            };
        }

        private void AnimatePanelMovement(Point newPosition)
        {
            if (_lastPanelPosition == null)
                return;

            var transform = (TranslateTransform)_panel.RenderTransform;

            double dx = _lastPanelPosition.Value.X - newPosition.X;
            double dy = _lastPanelPosition.Value.Y - newPosition.Y;

            if (Math.Abs(dx) < 0.5 && Math.Abs(dy) < 0.5)
                return;

            transform.BeginAnimation(TranslateTransform.XProperty, null);
            transform.BeginAnimation(TranslateTransform.YProperty, null);

            transform.X = dx;
            transform.Y = dy;

            var duration = TimeSpan.FromMilliseconds(280);

            var easing = new CubicEase
            {
                EasingMode = EasingMode.EaseOut
            };

            var animX = new DoubleAnimation
            {
                From = dx,
                To = 0,
                Duration = duration,
                EasingFunction = easing
            };

            var animY = new DoubleAnimation
            {
                From = dy,
                To = 0,
                Duration = duration,
                EasingFunction = easing
            };

            transform.BeginAnimation(TranslateTransform.XProperty, animX);
            transform.BeginAnimation(TranslateTransform.YProperty, animY);
            _isAnimated = false;
        }
        protected override int VisualChildrenCount => _visuals.Count;
        protected override Visual GetVisualChild(int index) => _visuals[index];
    }
}
