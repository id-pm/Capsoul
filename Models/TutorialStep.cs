using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Lingy.Models
{
    public class TutorialStep
    {
        public IReadOnlyList<FrameworkElement> Targets { get; }
        public string Text { get; }

        public TutorialStep(string text, IEnumerable<FrameworkElement> targets)
        {
            Targets = [.. targets];
            Text = text;
        }

        public TutorialStep(string text, FrameworkElement target)
        {
            Targets = [target];
            Text = text;
        }
    }
}
