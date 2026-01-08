using Lingy.Models;
using System.Collections.Generic;

namespace Lingy
{
    public interface ITutorialProvider
    {
        IReadOnlyList<TutorialStep> BuildTutorial();
    }
}
