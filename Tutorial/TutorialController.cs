using Lingy.Models;
using Lingy.UI.Adorners;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Documents;

namespace Lingy
{
    public class TutorialController
    {
        private readonly OverlayAdorner _overlay;
        private readonly List<TutorialStep> _steps = new();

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

        public void Next()
        {
            if (!IsRunning)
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
        }
    }
}
