using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace Lingy.UI.Controls
{
    public class SnippetButton : INotifyPropertyChanged
    {
        private bool _isDashed;
        public bool IsDashed
        {
            get => _isDashed;
            set
            {
                if (_isDashed != value)
                {
                    _isDashed = value;
                    OnPropertyChanged(nameof(IsDashed));
                }
            }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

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

        private string _pageName;
        public string PageName
        {
            get => _pageName;
            set
            {
                if (_pageName != value)
                {
                    _pageName = value;
                    OnPropertyChanged(nameof(PageName));
                }
            }
        }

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
        private Button _draggedButton;
        private bool _isDragging = false;
        private Button _selectedButton;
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
            //Buttons.Add(new SnippetButton { Text = "Dashboardasdasdasdas"});
            //Buttons.Add(new SnippetButton { Text = "Settings"});
            //Buttons.Add(new SnippetButton { Text = "About" });
            //ButtonList.ItemsSource = Buttons;
            AppState.Buttons.Add(new SnippetButton { Text = "Dashboardasdasdasdas" });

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
            _isDragging = false;
        }

        private void Button_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDragging)
            {
                var button = sender as Button;
                if (button != null)
                {
                    if (_selectedButton != null)
                        (_selectedButton.DataContext as SnippetButton).IsSelected = false;
                    _selectedButton = sender as Button;
                    (_selectedButton.DataContext as SnippetButton).IsDashed = false;
                    (_selectedButton.DataContext as SnippetButton).IsSelected = true;
                }
            }
            _isDragging = false;
        }

        private void Button_PreviewMouseMove(object sender, MouseEventArgs e)
        {

            if (e.LeftButton != MouseButtonState.Pressed) return;

            if(_draggedButton == null)
            {
                _draggedButton = sender as Button;
                SnippetButton item = _draggedButton.DataContext as SnippetButton;
                item.IsDashed = true;
                //Buttons.Remove(item);
                //ButtonList.ItemsSource.Cast<SnippetButton>().ToList().Remove(button);
                _startPoint = e.GetPosition(null);
            }

            Point mousePos = e.GetPosition(null);
            Vector diff = _startPoint - mousePos;

            if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                _isDragging = true;
                Button button = sender as Button;
                SnippetButton data = button.DataContext as SnippetButton;
                data.IsDashed = true;
                data.IsSelected = false;
                DragDropEffects result = DragDrop.DoDragDrop(button, data, DragDropEffects.Move);
                OnDragCompleted(result);
            }
        }

        private void OnDragCompleted(DragDropEffects result)
        {
            if (_draggedButton == null) return;
            if(_draggedButton == _selectedButton)
            {
                (_selectedButton.DataContext as SnippetButton).IsSelected = true;
            }
            (_draggedButton.DataContext as SnippetButton).IsDashed = false;
            _draggedButton = null;
        }

        private void Button_Drop(object sender, DragEventArgs e)
        {
            //SnippetButton source = e.Data.GetData(typeof(SnippetButton)) as SnippetButton;
            //SnippetButton target = (sender as Button).DataContext as SnippetButton;

            //int sourceIndex = Buttons.IndexOf(source);
            //int targetIndex = Buttons.IndexOf(target);

            //if (sourceIndex != targetIndex)
            //    Buttons.Move(sourceIndex, targetIndex);
        }
        private void Button_DragOver(object sender, DragEventArgs e)
        {
            Button hoveredButton = sender as Button;

            if (hoveredButton != null && hoveredButton != _draggedButton)
            {
                MoveCursorRelativeToButton(_draggedButton, hoveredButton);
                //Buttons.Move(Buttons.IndexOf(_draggedButton.DataContext as SnippetButton), Buttons.IndexOf(hoveredButton.DataContext as SnippetButton));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
           OnClick?.Invoke(sender, (sender as Button).Content.ToString());
        }

        public void AddButton(string text)
        {
            //Buttons.Add(new SnippetButton { Text = text});
        }

        public void RemoveButton()
        {
            //Buttons.Remove(btn);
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
