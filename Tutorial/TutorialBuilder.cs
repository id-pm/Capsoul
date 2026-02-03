using Capsoul.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using Loc = Capsoul.Services.LocalizationService;

namespace Capsoul.Tutorial
{
    public class TutorialBuilder(string PageName)
    {
        private readonly List<TutorialStep> _steps = [];
        private string StepText => Loc.Get($"{PageName}.Tutorial.{_steps.Count + 1}");
        public TutorialBuilder Step()
        {
            _steps.Add(
                new TutorialStep(StepText)
            );
            return this;
        }

        public TutorialBuilder Step(FrameworkElement target,Func<bool>? canGoNext = null,bool autoAdvance = false)
        {
            _steps.Add(
                new TutorialStep(StepText, target, canGoNext, autoAdvance)
            );
            return this;
        }

        public TutorialBuilder Step(IEnumerable<FrameworkElement>? targets = null,Func<bool>? condition = null,bool autoAdvance = false, TutorialHighlightMode mode = TutorialHighlightMode.BoundingRect)
        {
            _steps.Add(new TutorialStep(
                StepText,
                targets ?? [],
                condition,
                autoAdvance,
                mode
            ));

            return this;
        }

        public IReadOnlyList<TutorialStep> Build() => _steps;
    }
}
