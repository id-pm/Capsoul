using Lingy.Models;
using Lingy.UI.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Lingy.UI.Adorners
{
    public class SelectionAdorner : Adorner
    {
        private readonly VisualCollection _visuals;
        private readonly Button _innerButton;
        private readonly Button _adornedElement;
        private readonly Pen _pen;
        private const double InnerButtonSize = 20;

        public SelectionAdorner(Button adornedElement, bool isEditMode) : base(adornedElement)
        {
            _visuals = new VisualCollection(this);
            _adornedElement = adornedElement;
            _pen = new Pen(isEditMode ? Brushes.White : Brushes.Red, 2);
            var borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.BackgroundProperty, Brushes.Red);
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(InnerButtonSize / 2));
            borderFactory.SetValue(Border.BorderBrushProperty, Brushes.White);
            borderFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            var template = new ControlTemplate(typeof(Button));
            template.VisualTree = borderFactory;

            if (isEditMode)
            {
                var contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
                contentFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                contentFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

                // додаємо ContentPresenter в Border
                borderFactory.AppendChild(contentFactory);
                _innerButton = new Button
                {
                    Content = new TextBlock
                    {
                        Text = "X",
                        Foreground = Brushes.White,
                        FontWeight = FontWeights.Bold,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    },
                    Width = InnerButtonSize,
                    Height = InnerButtonSize,
                    Background = Brushes.Red,
                    BorderBrush = Brushes.White,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(0),
                    Margin = new Thickness(1, -1, 0, 0),
                    Style = null,
                    Cursor = Cursors.Hand,
                    Template = template
                };

                _innerButton.Click += _innerButton_Click;
                _visuals.Add(_innerButton);
                IsHitTestVisible = true;
            }
        }

        private void _innerButton_Click(object sender, RoutedEventArgs e)
        {
            AppState.Buttons.Remove(_adornedElement.DataContext as SnippetButton);
        }

        protected override int VisualChildrenCount => _visuals.Count;

        protected override Visual GetVisualChild(int index) => _visuals[index];

        protected override void OnRender(DrawingContext drawingContext)
        {
            if (!IsVisible) return;
            var rect = new Rect(AdornedElement.RenderSize);
            drawingContext.DrawRoundedRectangle(
                null,
                _pen,
                rect,
                6, 6
            );
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            if (_innerButton == null) return finalSize;
            _innerButton.Arrange(new Rect(
                finalSize.Width - InnerButtonSize,
                0,
                InnerButtonSize,
                InnerButtonSize
            ));
            return finalSize;
        }
    }
}
