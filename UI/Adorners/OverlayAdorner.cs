using Capsoul.Models;
using Capsoul.Tutorial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Capsoul.UI.Adorners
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

        private readonly List<FrameworkElement> _targets = new();
        private TutorialHighlightMode _highlightMode;

        private readonly Brush _overlayBrush;
        private readonly VisualCollection _visuals;
        private readonly TutorialPanel _panel;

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

            NextRequested += () => _isAnimated = true;
            PrevRequested += () => _isAnimated = true;

            _root.SizeChanged += (s, e) =>
            {
                InvalidateVisual();
                InvalidateArrange();
            };

            _visuals = new VisualCollection(this);
            _panel = new TutorialPanel();
            _panel.PrevRequested += () => PrevRequested?.Invoke();
            _panel.NextRequested += () => NextRequested?.Invoke();
            _panel.CloseRequested += () => Hide();
            _visuals.Add(_panel);
        }

        // =========================
        // PUBLIC API
        // =========================

        public void ShowStep(TutorialStep step)
        {
            DetachAllTargets();

            _targets.Clear();
            _targets.AddRange(step.Targets.Where(t => t != null));
            foreach (var target in _targets)
                AttachTargetHandlers(target);

            _panel.Text = step.Text;
            _highlightMode = step.Mode;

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
        // TARGET HANDLERS
        // =========================

        private void AttachTargetHandlers(FrameworkElement target)
        {
            target.SizeChanged += OnTargetChanged;
            target.IsVisibleChanged += OnTargetVisibilityChanged;
        }

        private void DetachTargetHandlers(FrameworkElement target)
        {
            target.SizeChanged -= OnTargetChanged;
            target.IsVisibleChanged -= OnTargetVisibilityChanged;
        }

        private void DetachAllTargets()
        {
            foreach (var t in _targets)
                DetachTargetHandlers(t);
        }

        private void OnTargetChanged(object sender, SizeChangedEventArgs e)
        {
            InvalidateVisual();
            InvalidateArrange();
        }

        private void OnTargetVisibilityChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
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

            Geometry geometry = new RectangleGeometry(
                new Rect(0, 0, _root.ActualWidth, _root.ActualHeight)
            );
            if (_highlightMode == TutorialHighlightMode.None)
            {
                dc.DrawRectangle(_overlayBrush, null,
                    new Rect(0, 0, _root.ActualWidth, _root.ActualHeight));
                return;
            }
            switch (_highlightMode)
            {
                case TutorialHighlightMode.Single:
                case TutorialHighlightMode.IndividualTargets:
                    {
                        foreach (var target in _targets.Where(t => t.IsVisible))
                        {
                            Rect rect = GetTargetRect(target);
                            geometry = new CombinedGeometry(
                                GeometryCombineMode.Exclude,
                                geometry,
                                CreateHole(rect)
                            );
                        }
                        break;
                    }

                case TutorialHighlightMode.BoundingRect:
                    {
                        Rect rect = GetBoundingTargetRect();
                        if (rect == Rect.Empty)
                            break;

                        geometry = new CombinedGeometry(
                            GeometryCombineMode.Exclude,
                            geometry,
                            CreateHole(rect)
                        );
                        break;
                    }
            }
            dc.DrawGeometry(_overlayBrush, null, geometry);
        }
        private static RectangleGeometry CreateHole(Rect rect)
        {
            const double padding = 4;
            const double radius = 6;

            return new RectangleGeometry(
                new Rect(
                    rect.X - padding,
                    rect.Y - padding,
                    rect.Width + padding * 2,
                    rect.Height + padding * 2
                ),
                radius,
                radius
            );
        }

        private Rect GetTargetRect(FrameworkElement target)
        {
            Point pos = target
                .TransformToAncestor(_root)
                .Transform(new Point(0, 0));

            return new Rect(
                pos.X,
                pos.Y,
                target.ActualWidth,
                target.ActualHeight
            );
        }

        private Rect GetBoundingTargetRect()
        {
            if (_targets.Count == 0)
                return Rect.Empty;

            Rect result = Rect.Empty;

            foreach (var target in _targets.Where(t => t.IsVisible))
            {
                Point pos = target
                    .TransformToAncestor(_root)
                    .Transform(new Point(0, 0));

                var rect = new Rect(
                    pos.X,
                    pos.Y,
                    target.ActualWidth,
                    target.ActualHeight
                );

                if (result == Rect.Empty)
                    result = rect;
                else
                    result.Union(rect);
            }

            return result;
        }
        

        // =========================
        // LAYOUT
        // =========================

        protected override Size MeasureOverride(Size constraint)
        {
            _panel.Measure(constraint);
            return base.MeasureOverride(constraint);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            if (!_isActive)
            {
                _panel.Arrange(new Rect(0, 0, 0, 0));
                _lastPanelPosition = null;
                return finalSize;
            }
            if (_targets.Count == 0)
            {
                var size = _panel.DesiredSize;

                var center = new Point(
                    (finalSize.Width - size.Width) / 2,
                    (finalSize.Height - size.Height) / 2
                );

                _panel.Arrange(new Rect(center, size));
                return finalSize;
            }
            Rect targetRect = GetBoundingTargetRect();

            if (targetRect == Rect.Empty)
            {
                _panel.Arrange(new Rect(0, 0, 0, 0));
                return finalSize;
            }

            Size panelSize = _panel.DesiredSize;
            var placement = ChoosePlacement(targetRect, panelSize, finalSize);
            Point newPos = CalculatePanelPosition(targetRect, panelSize, placement);

            newPos.X = Math.Max(8, Math.Min(newPos.X, finalSize.Width - panelSize.Width - 8));
            newPos.Y = Math.Max(8, Math.Min(newPos.Y, finalSize.Height - panelSize.Height - 8));

            _panel.Arrange(new Rect(newPos, panelSize));

            if (_isAnimated)
                AnimatePanelMovement(newPos);

            _lastPanelPosition = newPos;
            return finalSize;
        }

        // =========================
        // HELPERS
        // =========================

        private static TutorialPanelPlacement ChoosePlacement(Rect targetRect, Size panelSize, Size rootSize)
        {
            if (rootSize.Height - targetRect.Bottom >= panelSize.Height + 12)
                return TutorialPanelPlacement.Bottom;

            if (targetRect.Top >= panelSize.Height + 12)
                return TutorialPanelPlacement.Top;

            if (rootSize.Width - targetRect.Right >= panelSize.Width + 12)
                return TutorialPanelPlacement.Right;

            return TutorialPanelPlacement.Left;
        }

        private static Point CalculatePanelPosition(Rect targetRect, Size panelSize, TutorialPanelPlacement placement)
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

            var transform = EnsurePanelTransform();

            double dx = _lastPanelPosition.Value.X - newPosition.X;
            double dy = _lastPanelPosition.Value.Y - newPosition.Y;

            if (Math.Abs(dx) < 0.5 && Math.Abs(dy) < 0.5)
                return;

            transform.X = dx;
            transform.Y = dy;

            var anim = TimeSpan.FromMilliseconds(280);
            var easing = new CubicEase { EasingMode = EasingMode.EaseOut };

            transform.BeginAnimation(TranslateTransform.XProperty,
                new DoubleAnimation(dx, 0, anim) { EasingFunction = easing });

            transform.BeginAnimation(TranslateTransform.YProperty,
                new DoubleAnimation(dy, 0, anim) { EasingFunction = easing });

            _isAnimated = false;
        }
        private TranslateTransform EnsurePanelTransform()
        {
            if (_panel.RenderTransform is TranslateTransform t)
                return t;

            t = new TranslateTransform();
            _panel.RenderTransform = t;
            _panel.RenderTransformOrigin = new Point(0.5, 0.5);
            return t;
        }
        protected override int VisualChildrenCount => _visuals.Count;
        protected override Visual GetVisualChild(int index) => _visuals[index];
    }
}
