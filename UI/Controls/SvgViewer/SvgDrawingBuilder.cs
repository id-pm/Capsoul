using System;
using System.Windows.Media;

namespace Capsoul.UI.SvgViewer;

public static class SvgDrawingBuilder
{
    public static DrawingGroup Build(SvgDocument doc, double targetWidth = 0, double targetHeight = 0)
    {
        var group = new DrawingGroup();

        foreach (var circle in doc.Circles)
        {
            var geometry = new EllipseGeometry(
                new System.Windows.Point(circle.Cx, circle.Cy),
                circle.R,
                circle.R);

            Brush brush = Brushes.Transparent;

            if (!string.IsNullOrWhiteSpace(circle.Fill))
            {
                if (circle.Fill.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
                {
                    // Gradient already handled elsewhere (or later)
                    brush = Brushes.Transparent;
                }
                else
                {
                    try
                    {
                        brush = new SolidColorBrush(
                            (Color)ColorConverter.ConvertFromString(circle.Fill));
                    }
                    catch
                    {
                        brush = Brushes.Black;
                    }
                }
            }

            Pen? pen = null;
            if (!string.IsNullOrWhiteSpace(circle.Stroke) && circle.Stroke.ToLower() != "none")
            {
                pen = new Pen(ResolveBrush(circle.Stroke, doc), circle.StrokeWidth ?? 1.0)
                { MiterLimit = circle.StrokeMiterLimit ?? 10.0 };
            }

            group.Children.Add(new GeometryDrawing
            {
                Geometry = geometry,
                Brush = ResolveBrush(circle.Fill, doc),
                Pen = pen
            });

        }

        foreach (var path in doc.Paths)
        {
            var geometry = Geometry.Parse(path.Data);

            Brush brush = ResolveFill(path.Fill, doc);

            if (!string.IsNullOrWhiteSpace(path.Fill) && !path.Fill.Equals("none", StringComparison.CurrentCultureIgnoreCase))
            {
                try { brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(path.Fill.Trim())); }
                catch { brush = Brushes.Black; }
            }

            Pen? pen = null;
            if (!string.IsNullOrWhiteSpace(path.Stroke) && !path.Stroke.Equals("none", StringComparison.CurrentCultureIgnoreCase))
            {
                try
                {
                    pen = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString(path.Stroke.Trim())), path.StrokeWidth ?? 1.0)
                    { MiterLimit = path.StrokeMiterLimit ?? 10.0 };
                }
                catch { pen = new Pen(Brushes.Black, path.StrokeWidth ?? 1.0); }
            }

            group.Children.Add(new GeometryDrawing
            {
                Geometry = geometry,
                Brush = brush,
                Pen = pen
            });
        }

        // Scale to targetWidth / targetHeight while keeping aspect ratio
        if (targetWidth > 0 && targetHeight > 0 && doc.ViewBoxWidth > 0 && doc.ViewBoxHeight > 0)
        {
            double scaleX = targetWidth / doc.ViewBoxWidth;
            double scaleY = targetHeight / doc.ViewBoxHeight;
            double uniformScale = Math.Min(scaleX, scaleY); // keep aspect ratio

            group.Transform = new ScaleTransform(uniformScale, uniformScale);
        }

        return group;
    }

    private static Brush ResolveBrush(string? brushValue, SvgDocument doc)
    {
        if (string.IsNullOrWhiteSpace(brushValue))
            return Brushes.Transparent;

        // Gradient fill
        if (brushValue.StartsWith("url(", StringComparison.OrdinalIgnoreCase) &&
            brushValue.EndsWith(')'))
        {
            var id = brushValue.Substring(5, brushValue.Length - 6);
            if (doc.LinearGradients.TryGetValue(id, out var g))
            {
                var brush = new LinearGradientBrush
                {
                    MappingMode = g.UserSpaceOnUse ? BrushMappingMode.Absolute : BrushMappingMode.RelativeToBoundingBox,
                    StartPoint = new System.Windows.Point(g.X1, g.Y1),
                    EndPoint = new System.Windows.Point(g.X2, g.Y2)
                };

                foreach (var stop in g.Stops)
                    brush.GradientStops.Add(stop);

                brush.Freeze();
                return brush;
            }
        }

        // Solid color
        try
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(brushValue));
        }
        catch
        {
            return Brushes.Black;
        }
    }


    private static Brush ResolveFill(string? fill, SvgDocument doc)
    {
        if (string.IsNullOrWhiteSpace(fill))
            return Brushes.Transparent;

        if (fill.StartsWith("url(#") && fill.EndsWith(")"))
        {
            var id = fill[5..^1];

            if (doc.LinearGradients.TryGetValue(id, out var g))
            {
                var brush = new LinearGradientBrush();

                if (g.UserSpaceOnUse)
                {
                    brush.MappingMode = BrushMappingMode.Absolute;
                    brush.StartPoint = new System.Windows.Point(g.X1, g.Y1);
                    brush.EndPoint = new System.Windows.Point(g.X2, g.Y2);
                }
                else
                {
                    brush.MappingMode = BrushMappingMode.RelativeToBoundingBox;
                    brush.StartPoint = new System.Windows.Point(g.X1, g.Y1);
                    brush.EndPoint = new System.Windows.Point(g.X2, g.Y2);
                }

                foreach (var stop in g.Stops)
                    brush.GradientStops.Add(stop);

                brush.Freeze();
                return brush;
            }
        }

        try
        {
            return new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(fill));
        }
        catch
        {
            return Brushes.Black;
        }
    }


}
