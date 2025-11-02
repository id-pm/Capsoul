using Lingy.UI.Adorners;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;


namespace Lingy.UI.Controls
{
    public class SnippetButton : INotifyPropertyChanged
    {
        
        private string _text;
        public string Text
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged(nameof(Text));
                }
            }
        }
        public Button UIElement { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Interaction logic for SnippetPanelEditor.xaml
    /// </summary>
    public partial class TextSnippetPanel : UserControl, INotifyPropertyChanged
    {
        public bool IsEditMode
        {
            get => (bool)GetValue(IsEditModeProperty);
            set => SetValue(IsEditModeProperty, value);
        }

        public static readonly DependencyProperty IsEditModeProperty =
            DependencyProperty.Register(nameof(IsEditMode), typeof(bool), typeof(TextSnippetPanel), new PropertyMetadata(false));
       
        
        public event EventHandler<string> OnClick;
        public event PropertyChangedEventHandler PropertyChanged;

        private Point _startPoint;
        private Button _selectedButton;
        private WrapPanel _wrapPanel;

        private Adorner _selectionAdorner;
        private Button SelectedButton
        {
            get => _selectedButton;
            set
            {
                RemoveCurrentAdorner();
                _selectedButton = value;
                if(_selectedButton != null)
                    ShowAdorner(new SelectionAdorner(_selectedButton, IsEditMode));
            }
        }
        private bool _isDragging = false;
        public double Zoom
        {
            get => (double)GetValue(ZoomProperty);
            set {
                SetValue(ZoomProperty, value);
                OnPropertyChanged(nameof(Zoom));
            }
        }
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public static readonly DependencyProperty ZoomProperty =
            DependencyProperty.Register(nameof(Zoom), typeof(double), typeof(TextSnippetPanel),
                new PropertyMetadata(1.0));
        //public int HeightPanel
        //{
        //    get => (int)GetValue(HeightPanelProperty);
        //    set => SetValue(HeightPanelProperty, value);
        //}

        //public static readonly DependencyProperty HeightPanelProperty =
        //    DependencyProperty.Register(nameof(HeightPanel), typeof(int), typeof(SnippetPanelEditor),
        //        new PropertyMetadata(450));

        public TextSnippetPanel()
        {
            InitializeComponent();
            DataContext = AppState.Instance;
        }
        internal void Enter()
        {
            if (SelectedButton == null)
               SelectedButton = ((_wrapPanel.Children[0] as ContentPresenter)?.Content as SnippetButton)?.UIElement;
            SelectedButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        internal void Unselect()
        {
            SelectedButton = null;
        }
        public void HandleArrowNavigation(Key key)
        {
            if (_wrapPanel == null || _wrapPanel.Children.Count == 0)
                return;

            if (SelectedButton == null)
                SelectedButton = ((_wrapPanel.Children[0] as ContentPresenter)?.Content as SnippetButton)?.UIElement;

            var selectedButton = _selectedButton;
            int index = AppState.Buttons.IndexOf(selectedButton.DataContext as SnippetButton);
            if (index < 0)
                return;

            int newIndex = index;

            switch (key)
            {
                case Key.Left:
                    if (index > 0) newIndex = index - 1;
                    break;

                case Key.Right:
                    if (index < _wrapPanel.Children.Count - 1) newIndex = index + 1;
                    break;

                case Key.Up:
                case Key.Down:
                    {
                        var s =  VisualTreeHelper.GetParent(selectedButton);
                        var currentPos = selectedButton.TransformToAncestor(_wrapPanel).Transform(new Point(0, selectedButton.ActualHeight / 2));
                        Point bestDistance = new Point(double.MaxValue, double.MaxValue);
                        int dir = key == Key.Up ? -1 : 1;
                        int bestIndex = index;
                        int firstIndex = dir < 0 ? -1 : _wrapPanel.Children.Count - 1;
                        int lastIndex = dir < 0 ? 0 : _wrapPanel.Children.Count;
                        int start = index + dir;
                        for (int i = start; i >= 0 && i < _wrapPanel.Children.Count; i += dir)
                        {
                            var child = _wrapPanel.Children[i] as FrameworkElement;
                            if (child == null) continue;

                            var pos = child.TransformToAncestor(_wrapPanel).Transform(new Point(0, child.ActualHeight / 2));

                            double dy = Math.Abs(pos.Y - currentPos.Y);
                            double dx = Math.Abs(pos.X - currentPos.X);

                            if (dx < bestDistance.X && dy != 0)
                            {
                                if (dy > bestDistance.Y) continue;
                                bestDistance.X = dx;
                                bestDistance.Y = dy;
                                bestIndex = i;
                            }
                        }

                        if (bestIndex != index)
                            newIndex = bestIndex;

                        break;
                    }
            }

            var newButton = ((_wrapPanel.Children[newIndex] as ContentPresenter)?.Content as SnippetButton)?.UIElement;
            if (newButton != null)
                SelectedButton = newButton;
        }

        private void Button_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is SnippetButton model)
            {
                model.UIElement = btn;
            }
        }

        private void Button_Unloaded(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is SnippetButton model)
            {
                model.UIElement = null;
            }
        }
        private void ButtonList_Loaded(object sender, RoutedEventArgs e)
        {
            ButtonList.ApplyTemplate();

            var itemsPresenter = FindVisualChild<ItemsPresenter>(ButtonList);
            if (itemsPresenter == null)
            {
                var scrollViewer = FindVisualChild<ScrollViewer>(ButtonList);
                if (scrollViewer != null)
                {
                    itemsPresenter = FindVisualChild<ItemsPresenter>(scrollViewer);
                }
            }

            var wrapPanel = FindVisualChild<WrapPanel>(itemsPresenter);

            if (wrapPanel != null)
            {
                _wrapPanel = wrapPanel;
            }
            else
            {
                Debug.WriteLine("⚠️ WrapPanel не знайдено навіть після ApplyTemplate");
            }
        }
        private static T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            int count = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                    return result;

                var subChild = FindVisualChild<T>(child);
                if (subChild != null)
                    return subChild;
            }
            return null;
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (IsEditMode)
                ButtonList.ItemTemplate = (DataTemplate)FindResource("EditButtonTemplate");
            else
                ButtonList.ItemTemplate = (DataTemplate)FindResource("NormalButtonTemplate");
        }

        private void Button_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _startPoint = e.GetPosition(null);
            SelectedButton = sender as Button;
            ShowAdorner(new SelectionAdorner(SelectedButton, IsEditMode));
            _isDragging = false;
        }
        private void ShowAdorner(Adorner adorner)
        {
            RemoveCurrentAdorner();
            var adornerLayer = AdornerLayer.GetAdornerLayer(SelectedButton);
            if (adornerLayer == null) return;
            _selectionAdorner = adorner;
            adornerLayer.Add(_selectionAdorner);
        }
        private void RemoveCurrentAdorner()
        {
            if (_selectionAdorner == null) return;
            var adornerLayer = AdornerLayer.GetAdornerLayer(_selectionAdorner.AdornedElement);
            adornerLayer?.Remove(_selectionAdorner);
            _selectionAdorner = null;
        }
        private void Button_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (SelectedButton != null)
            {
                var sb = SelectedButton.DataContext as SnippetButton;
                SelectedButton = SelectedButton;
            }
            _isDragging = false;
        }
        private void Button_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;

            
            Point mousePos = e.GetPosition(null);
            Vector diff = _startPoint - mousePos;

            if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                _isDragging = true;
                if (SelectedButton != null)
                {
                    ShowAdorner(new DragAdorner(SelectedButton));
                }
                Button button = sender as Button;
                SnippetButton data = button.DataContext as SnippetButton;
                DragDropEffects result = DragDrop.DoDragDrop(button, data, DragDropEffects.Move);
                OnDragCompleted(result);
            }
        }
        private void OnDragCompleted(DragDropEffects result)
        {
            AppState.Instance.SaveSettings();
            var sb = SelectedButton.DataContext as SnippetButton;
            SelectedButton = SelectedButton;
        }
        private void Button_DragOver(object sender, DragEventArgs e)
        {
            Button hoveredButton = sender as Button;

            if (hoveredButton != null && hoveredButton != SelectedButton)
            {
                var Buttons = AppState.Buttons;
                MoveCursorRelativeToButton(SelectedButton, hoveredButton);
                Buttons.Move(Buttons.IndexOf(SelectedButton.DataContext as SnippetButton), Buttons.IndexOf(hoveredButton.DataContext as SnippetButton));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
           OnClick?.Invoke(sender, (sender as Button).Content.ToString());
        }

        public static void AddButton(string text)
        {
            AppState.Buttons.Add(new SnippetButton { Text = text});
        }
        private void MoveCursorRelativeToButton(Button btn, Button target)
        {
            var btnPoint = btn.PointToScreen(new Point(0, 0));
            var targetPoint = target.PointToScreen(new Point(0, 0));
            
            if (targetPoint.Y != btnPoint.Y)
                return;
            
            int newX;

            var w = btn.ActualWidth < target.ActualWidth ? btn.ActualWidth : target.ActualWidth;

            if (btnPoint.X < targetPoint.X)
            {
                newX = (int)(targetPoint.X + target.ActualWidth - w / 2);
            }
            else
            {
                newX = (int)(targetPoint.X + w / 2);
            }

            SetCursorPos(newX, (int)(targetPoint.Y + target.ActualHeight/2));
        }

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);
    }
}
