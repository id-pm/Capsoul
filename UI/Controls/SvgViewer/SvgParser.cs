using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Media;
using System.Xml.Linq;

namespace Capsoul.UI.SvgViewer;

public static class SvgParser
{
    public static SvgDocument Parse(string svgContent)
    {

        var doc = XDocument.Parse(svgContent);
        var svg = new SvgDocument();
        XNamespace ns = doc.Root!.Name.Namespace;

        var viewBoxAttr = doc.Root.Attribute("viewBox")?.Value;
        if (!string.IsNullOrEmpty(viewBoxAttr))
        {
            var parts = viewBoxAttr.Split(' ');
            if (parts.Length == 4 &&
                double.TryParse(parts[2], out var vbWidth) &&
                double.TryParse(parts[3], out var vbHeight))
            {
                svg.ViewBoxWidth = vbWidth;
                svg.ViewBoxHeight = vbHeight;
            }
        }
        var svgRootFill = doc.Root.Attribute("fill")?.Value;

        var styleMap = new Dictionary<string, Dictionary<string, string>>();

        foreach (var lg in doc.Descendants(ns + "linearGradient"))
        {
            var id = lg.Attribute("id")?.Value;
            if (string.IsNullOrEmpty(id))
                continue;

            var units = lg.Attribute("gradientUnits")?.Value;

            var gradient = new SvgLinearGradient
            {
                Id = id,
                X1 = Parse(lg.Attribute("x1")?.Value, 0),
                Y1 = Parse(lg.Attribute("y1")?.Value, 0),
                X2 = Parse(lg.Attribute("x2")?.Value, 0),
                Y2 = Parse(lg.Attribute("y2")?.Value, 1),
                UserSpaceOnUse = units == "userSpaceOnUse"
            };

            foreach (var stop in lg.Elements(ns + "stop"))
            {
                var offsetRaw = stop.Attribute("offset")?.Value ?? "0";
                var colorRaw = stop.Attribute("stop-color")?.Value;

                if (colorRaw == null)
                    continue;

                var offset = offsetRaw.EndsWith("%")
                    ? double.Parse(offsetRaw.TrimEnd('%')) / 100.0
                    : double.Parse(offsetRaw);

                gradient.Stops.Add(
                    new GradientStop(
                        (Color)ColorConverter.ConvertFromString(colorRaw),
                        offset));
            }

            svg.LinearGradients[id] = gradient;
        }

        static double Parse(string? v, double def)
            => double.TryParse(v, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var d)
                ? d
                : def;


        foreach (var styleNode in doc.Descendants(ns + "style"))
        {
            var css = styleNode.Value;

            var blockRegex = new Regex(@"\.(?<class>[^\s{]+)\s*{(?<body>[^}]*)}", RegexOptions.Multiline);
            foreach (Match block in blockRegex.Matches(css))
            {
                var cls = block.Groups["class"].Value;
                var body = block.Groups["body"].Value;

                var props = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                var propRegex = new Regex(@"(?<name>[a-zA-Z\-]+)\s*:\s*(?<value>[^;]+);?");
                foreach (Match prop in propRegex.Matches(body))
                {
                    var name = prop.Groups["name"].Value.Trim();
                    var value = prop.Groups["value"].Value.Trim();

                    if (value.Equals("none", StringComparison.OrdinalIgnoreCase) ||
                        value.Equals("transparent", StringComparison.OrdinalIgnoreCase))
                    {
                        value = null;
                    }

                    props[name] = value;
                }

                styleMap[cls] = props;
            }
        }

        foreach (var path in doc.Descendants(ns + "path"))
        {
            var data = path.Attribute("d")?.Value ?? "";
            var fill = path.Attribute("fill")?.Value?.Trim().TrimEnd(';');
            var stroke = path.Attribute("stroke")?.Value?.Trim();
            var strokeWidth = path.Attribute("stroke-width")?.Value;
            var strokeMiter = path.Attribute("stroke-miterlimit")?.Value;

            var cls = path.Attribute("class")?.Value;
            if (!string.IsNullOrEmpty(cls) && styleMap.TryGetValue(cls, out var props))
            {
                if (string.IsNullOrEmpty(fill) && props.TryGetValue("fill", out var f)) fill = f;
                if (string.IsNullOrEmpty(stroke) && props.TryGetValue("stroke", out var s)) stroke = s;
                if (string.IsNullOrEmpty(strokeWidth) && props.TryGetValue("stroke-width", out var sw)) strokeWidth = sw;
                if (string.IsNullOrEmpty(strokeMiter) && props.TryGetValue("stroke-miterlimit", out var ml)) strokeMiter = ml;
            }

            svg.Paths.Add(new SvgPath
            {
                Data = data,
                Fill = Normalize(fill ?? svgRootFill),
                Stroke = Normalize(stroke),
                StrokeWidth = double.TryParse(strokeWidth, out var swd) ? swd : (double?)null,
                StrokeMiterLimit = double.TryParse(strokeMiter, out var mld) ? mld : (double?)null,
            });
        }

        foreach (var circle in doc.Descendants(ns + "circle"))
        {
            string? fill = circle.Attribute("fill")?.Value;

            var cls = circle.Attribute("class")?.Value;
            if (fill == null && !string.IsNullOrEmpty(cls) && styleMap.TryGetValue(cls, out var props))
            {
                if (props.TryGetValue("fill", out var f))
                    fill = f;
            }

            svg.Circles.Add(new SvgCircle
            {
                Cx = double.TryParse(circle.Attribute("cx")?.Value, out var cx) ? cx : 0,
                Cy = double.TryParse(circle.Attribute("cy")?.Value, out var cy) ? cy : 0,
                R = double.TryParse(circle.Attribute("r")?.Value, out var r) ? r : 0,
                Fill = Normalize(fill ?? svgRootFill)
            });
        }

        foreach (var circle in doc.Descendants(ns + "circle"))
        {
            svg.Circles.Add(new SvgCircle
            {
                Cx = double.TryParse(circle.Attribute("cx")?.Value, out var cx) ? cx : 0,
                Cy = double.TryParse(circle.Attribute("cy")?.Value, out var cy) ? cy : 0,
                R = double.TryParse(circle.Attribute("r")?.Value, out var r) ? r : 0,
                Fill = Normalize(circle.Attribute("fill")?.Value ?? svgRootFill)
            });
        }


        static string? Normalize(string? val)
        {
            if (val == null) return null;
            if (val.Equals("none", StringComparison.OrdinalIgnoreCase) ||
                val.Equals("transparent", StringComparison.OrdinalIgnoreCase))
                return null;
            return val;
        }

        return svg;
    }
}