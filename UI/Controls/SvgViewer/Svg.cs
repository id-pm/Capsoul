using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Resources;
using System.Xml.Linq;

namespace Capsoul.UI.SvgViewer;

public class Svg : FrameworkElement
{
    public static readonly DependencyProperty FileNameProperty =
     DependencyProperty.Register(
         nameof(FileName),
         typeof(string),
         typeof(Svg),
         new FrameworkPropertyMetadata(
             null,
             FrameworkPropertyMetadataOptions.AffectsRender,
             OnSvgSourceChanged));

    public string? FileName
    {
        get => (string?)GetValue(FileNameProperty);
        set => SetValue(FileNameProperty, value);
    }

    public static readonly DependencyProperty FillProperty =
        DependencyProperty.Register(
            nameof(Fill),
            typeof(Brush),
            typeof(Svg),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnFillChanged));

    public Brush Fill
    {
        get => (Brush)GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    private static void OnFillChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((Svg)d).UpdateFill();

    private DrawingGroup? _drawingGroup;
    private DrawingImage? _image;

    private double _originalWidth = 24;
    private double _originalHeight = 24;

    public static readonly DependencyProperty PathProperty =
        DependencyProperty.Register(
            nameof(Path),
            typeof(string),
            typeof(Svg),
            new FrameworkPropertyMetadata(
                "Color",
                FrameworkPropertyMetadataOptions.AffectsRender,
                OnSvgSourceChanged));

    private static void OnSvgSourceChanged(
    DependencyObject d,
    DependencyPropertyChangedEventArgs e)
    {
        ((Svg)d).LoadSvgFromName();
    }

    public string Path
    {
        get => (string)GetValue(PathProperty);
        set => SetValue(PathProperty, value);
    }


    private void LoadSvgFromName()
    {
        if (string.IsNullOrWhiteSpace(FileName)) return;

        var resourceUri = $"pack://application:,,,/Capsoul;component/Icons/{Path}/{FileName}.svg";

        try
        {
            var uri = new Uri(resourceUri, UriKind.RelativeOrAbsolute);
            StreamResourceInfo? info = Application.GetResourceStream(uri);

            if (info == null)
            {
                SetPlaceholder();
                return;
            }

            string svgContent;
            using (var reader = new StreamReader(info.Stream))
                svgContent = reader.ReadToEnd();

            ParseViewBox(svgContent, out _originalWidth, out _originalHeight);

            var doc = SvgParser.Parse(svgContent);
            var drawing = SvgDrawingBuilder.Build(doc);
            drawing.Freeze();

            _drawingGroup = drawing.Clone();

            if (Fill != null && !ContainsGradient(_drawingGroup))
                UpdateFill();
        }
        catch
        {
            SetPlaceholder();
        }
    }

    private void SetPlaceholder()
    {
        _drawingGroup = new DrawingGroup();
        _drawingGroup.Children.Add(new GeometryDrawing(
            Brushes.LightGray,
            new Pen(Brushes.DarkGray, 1),
            new RectangleGeometry(new Rect(0, 0, 24, 24))
        ));

        _image = new DrawingImage(_drawingGroup);
        _image.Freeze();
        InvalidateVisual();
    }

    private static bool ContainsGradient(Drawing drawing)
    {
        if (drawing is GeometryDrawing geo)
        {
            return geo.Brush is GradientBrush;
        }

        if (drawing is DrawingGroup group)
        {
            foreach (var child in group.Children)
            {
                if (ContainsGradient(child))
                    return true;
            }
        }

        return false;
    }
    private static void ParseViewBox(string svgContent, out double width, out double height)
    {
        width = 24;
        height = 24;

        try
        {
            var xdoc = XDocument.Parse(svgContent);
            var svg = xdoc.Root;
            if (svg == null) return;

            var vbAttr = svg.Attribute("viewBox");
            if (vbAttr != null)
            {
                var parts = vbAttr.Value.Split(' ');
                if (parts.Length == 4 &&
                    double.TryParse(parts[2], out double w) &&
                    double.TryParse(parts[3], out double h))
                {
                    width = w;
                    height = h;
                }
            }
            else
            {
                var wAttr = svg.Attribute("width");
                var hAttr = svg.Attribute("height");
                if (wAttr != null) double.TryParse(wAttr.Value, out width);
                if (hAttr != null) double.TryParse(hAttr.Value, out height);
            }
        }
        catch { }
    }

    private void UpdateFill()
    {
        if (_drawingGroup == null)
            return;

        var clone = _drawingGroup.Clone();

        ApplyFillRecursive(clone, Fill);

        _drawingGroup = clone;
        InvalidateVisual();
    }
    private static void ApplyFillRecursive(Drawing drawing, Brush fill)
    {
        if (drawing is GeometryDrawing geo)
        {
            geo.Brush = fill;
        }
        else if (drawing is DrawingGroup group)
        {
            foreach (var child in group.Children)
                ApplyFillRecursive(child, fill);
        }
    }


    protected override void OnRender(DrawingContext dc)
    {
        if (_drawingGroup == null) return;

        double scaleX = ActualWidth / _originalWidth;
        double scaleY = ActualHeight / _originalHeight;
        double scale = Math.Min(scaleX, scaleY);

        double offsetX = (ActualWidth - _originalWidth * scale) / 2;
        double offsetY = (ActualHeight - _originalHeight * scale) / 2;

        dc.PushTransform(new TranslateTransform(offsetX, offsetY));
        dc.PushTransform(new ScaleTransform(scale, scale));

        dc.DrawDrawing(_drawingGroup);

        dc.Pop();
        dc.Pop();
    }

}
