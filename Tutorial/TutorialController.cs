using Capsoul.Models;
using Capsoul.UI.Adorners;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Threading;

namespace Capsoul
{
    public class TutorialController
    {
        private readonly OverlayAdorner _overlay;
        private readonly List<TutorialStep> _steps = [];

        public int CurrentIndex { get; private set; } = -1;
        public bool IsRunning { get; private set; }

        public TutorialController(FrameworkElement frameworkElement)
        {
            var adornerLayer = AdornerLayer.GetAdornerLayer(frameworkElement);

            if (adornerLayer == null)
            {
                MessageBox.Show("AdornerLayer not found");
                return;
            }
            _overlay = new OverlayAdorner(frameworkElement);
            adornerLayer.Add(_overlay);
            _overlay.NextRequested += Next;
            _overlay.PrevRequested += Previous;
            _overlay.CloseRequested += Stop;
        }

        // ======================
        // STEPS
        // ======================

        public void AddStep(TutorialStep step)
        {
            _steps.Add(step);
        }
        public void LoadSteps(IReadOnlyList<TutorialStep> steps)
        {
            _steps.Clear();
            _steps.AddRange(steps);
        }
        // ======================
        // LIFECYCLE
        // ======================

        public void Start()
        {
            if (_steps.Count == 0)
                return;

            IsRunning = true;
            CurrentIndex = 0;

            _overlay.Show();
            ShowCurrentStep();
        }

        public void Stop()
        {
            IsRunning = false;
            CurrentIndex = -1;

            _overlay.Hide();
        }

        // ======================
        // NAVIGATION
        // ======================
        private bool CanGoNext()
        {
            var step = _steps[CurrentIndex];

            return step.CanGoNext?.Invoke() ?? true;
        }

        public void Next()
        {
            if (!IsRunning)
                return;

            if (!CanGoNext())
                return;

            if (CurrentIndex < _steps.Count - 1)
            {
                CurrentIndex++;
                ShowCurrentStep();
            }
            else
            {
                Stop();
            }
        }


        public void Previous()
        {
            if (!IsRunning || CurrentIndex <= 0)
                return;

            CurrentIndex--;
            ShowCurrentStep();
        }

        // ======================
        // INTERNAL
        // ======================

        private void ShowCurrentStep()
        {
            var step = _steps[CurrentIndex];

            _overlay.ShowStep(step);

            if (step.AutoAdvance && step.CanGoNext != null)
            {
                StartAutoCheck();
            }
        }
        private DispatcherTimer? _autoTimer;

        private void StartAutoCheck()
        {
            _autoTimer?.Stop();

            _autoTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };

            _autoTimer.Tick += (_, _) =>
            {
                if (CanGoNext())
                {
                    _autoTimer.Stop();
                    Next();
                }
            };

            _autoTimer.Start();
        }
    }
}
