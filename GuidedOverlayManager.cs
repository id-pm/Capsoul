using Lingy.UI.Controls;
using Lingy.UI.Windows;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lingy
{
    public class GuidedStep
    {
        public FrameworkElement Target { get; set; }
        public string Text { get; set; }
    }

    public class GuidedOverlayManager
    {
        private readonly Window _mainWindow;
        private readonly OverlayWindow _overlayWindow;
        private readonly BubbleHint _bubble;

        private readonly List<GuidedStep> _steps = new();
        private int _index = -1;

        public GuidedOverlayManager(Window mainWindow)
        {
            _mainWindow = mainWindow;

            // create overlay window
            _overlayWindow = new OverlayWindow();
            _overlayWindow.Owner = mainWindow;

            // bubble hint is still a Popup (not in tree)
            _bubble = new BubbleHint();
        }

        public void AddStep(GuidedStep step) => _steps.Add(step);

        public void Start()
        {
            PositionOverlay();
            _overlayWindow.Show();

            _index = -1;
            Next();
        }

        public void Next()
        {
            _index++;
            if (_index >= _steps.Count)
            {
                Hide();
                return;
            }

            ShowStep(_steps[_index]);
        }

        public void Hide()
        {
            _overlayWindow.Hide();
            _bubble.HideBubble();
        }

        private void PositionOverlay()
        {
            var p = _mainWindow.PointToScreen(new Point(0, 0));

            _overlayWindow.Left = p.X;
            _overlayWindow.Top = p.Y;

            _overlayWindow.Width = _mainWindow.ActualWidth;
            _overlayWindow.Height = _mainWindow.ActualHeight;
        }

        private void ShowStep(GuidedStep step)
        {
            PositionOverlay();

            // compute pos relative to overlay window
            Point p = step.Target.TransformToAncestor(_mainWindow)
                                 .Transform(new Point(0, 0));

            Rect r = new Rect(p.X, p.Y, step.Target.ActualWidth, step.Target.ActualHeight);

            //_overlayWindow.Overlay.HoleElement = step.Target;

            ShowBubbleRelativeTo(r, step.Text);
        }

        private void ShowBubbleRelativeTo(Rect target, string text)
        {
            _bubble.Bubble.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Size bubbleSize = _bubble.Bubble.DesiredSize;
            double gap = 12;

            Point screenTarget = _mainWindow.PointToScreen(new Point(target.X, target.Y));

            var below = new Point(screenTarget.X, screenTarget.Y + target.Height + gap);
            var above = new Point(screenTarget.X, screenTarget.Y - bubbleSize.Height - gap);
            var right = new Point(screenTarget.X + target.Width + gap, screenTarget.Y);
            var left = new Point(screenTarget.X - bubbleSize.Width - gap, screenTarget.Y);

            var screen = SystemParameters.WorkArea;

            if (below.Y + bubbleSize.Height <= screen.Bottom)
                _bubble.Show(below, BubbleHint.ArrowDirection.Top, text);
            else if (above.Y >= screen.Top)
                _bubble.Show(above, BubbleHint.ArrowDirection.Bottom, text);
            else if (right.X + bubbleSize.Width <= screen.Right)
                _bubble.Show(right, BubbleHint.ArrowDirection.Left, text);
            else
                _bubble.Show(left, BubbleHint.ArrowDirection.Right, text);
        }
    }

}
