using System.Collections.Generic;
using System.Windows;

namespace Lingy.Models
{
    public enum TutorialHighlightMode
    {
        IndividualTargets,
        BoundingRect,
        Single
    }
    public class TutorialStep
    {
        public TutorialHighlightMode Mode {  get; }
        public IReadOnlyList<FrameworkElement> Targets { get; }
        public string Text { get; }

        public TutorialStep(string text, IEnumerable<FrameworkElement> targets, TutorialHighlightMode mode = TutorialHighlightMode.BoundingRect)
        {
            Targets = [.. targets];
            Text = text;
            Mode = mode == TutorialHighlightMode.Single ? TutorialHighlightMode.IndividualTargets : mode;
        }

        public TutorialStep(string text, FrameworkElement target)
        {
            Targets = [target];
            Text = text;
            Mode = TutorialHighlightMode.Single;
        }
    }
}
