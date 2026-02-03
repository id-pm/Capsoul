using Capsoul.Models;
using System.Collections.Generic;

namespace Capsoul
{
    public interface ITutorialProvider
    {
        IReadOnlyList<TutorialStep> BuildTutorial();
    }
}
