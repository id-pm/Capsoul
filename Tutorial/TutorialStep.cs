using System;
using System.Collections.Generic;
using System.Windows;

namespace Capsoul.Models
{
    public enum TutorialHighlightMode
    {
        None,
        IndividualTargets,
        BoundingRect,
        Single
    }

    public class TutorialStep
    {
        public TutorialHighlightMode Mode { get; }
        public IReadOnlyList<FrameworkElement> Targets { get; }
        public string Text { get; }

        public Func<bool>? CanGoNext { get; }

        public bool AutoAdvance { get; }

        public TutorialStep(
            string text,
            IEnumerable<FrameworkElement> targets,
            Func<bool>? canGoNext = null,
            bool autoAdvance = false,
            TutorialHighlightMode mode = TutorialHighlightMode.BoundingRect)
        {
            Targets = [.. targets];
            Text = text;
            Mode = mode == TutorialHighlightMode.Single
                ? TutorialHighlightMode.IndividualTargets
                : mode;

            CanGoNext = canGoNext;
            AutoAdvance = autoAdvance;
        }

        public TutorialStep(
            string text,
            FrameworkElement target,
            Func<bool>? canGoNext = null,
            bool autoAdvance = false)
        {
            Targets = [target];
            Text = text;
            Mode = TutorialHighlightMode.Single;
            CanGoNext = canGoNext;
            AutoAdvance = autoAdvance;
        }
        public TutorialStep(
            string text,
            Func<bool>? canGoNext = null,
            bool autoAdvance = false)
        {
            Text = text;
            Targets = Array.Empty<FrameworkElement>();
            Mode = TutorialHighlightMode.None;
            CanGoNext = canGoNext;
            AutoAdvance = autoAdvance;
        }
    }
}
