using System.Collections.Generic;

namespace Capsoul.UI.SvgViewer;

public class SvgDocument
{

    public string? RootFill { get; set; }

    public double ViewBoxWidth { get; set; }
    public double ViewBoxHeight { get; set; }

    public List<SvgPath> Paths { get; } = new();
    public List<SvgCircle> Circles { get; } = new();

    public Dictionary<string, SvgLinearGradient> LinearGradients { get; } = new();
}