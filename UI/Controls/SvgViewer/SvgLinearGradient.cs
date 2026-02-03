using System.Collections.Generic;
using System.Windows.Media;

namespace Capsoul.UI.SvgViewer;

public class SvgLinearGradient
{
    public string Id { get; init; } = null!;

    public double X1 { get; init; }
    public double Y1 { get; init; }
    public double X2 { get; init; }
    public double Y2 { get; init; }

    public bool UserSpaceOnUse { get; init; }

    public List<GradientStop> Stops { get; } = new();
}
