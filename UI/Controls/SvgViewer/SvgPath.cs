namespace Capsoul.UI.SvgViewer;

public sealed class SvgPath
{
    public string Data { get; set; } = "";
    public string? Fill { get; set; }
    public string Stroke { get; set; }
    public double? StrokeWidth { get; set; }
    public double? StrokeMiterLimit { get; set; }

}