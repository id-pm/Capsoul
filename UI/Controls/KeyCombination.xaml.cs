using Capsoul.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Capsoul.UI.Controls
{
    /// <summary>
    /// Interaction logic for KeyCombination.xaml
    /// </summary>
    public partial class KeyCombination : UserControl
    {
        public ObservableCollection<KeyComboItem> Keys
        {
            get => (ObservableCollection<KeyComboItem>)GetValue(KeysProperty);
            set
            {
                if(value.Count > 0)
                    value[^1].IsLast = true;

                SetValue(KeysProperty, value);
            }
        }

        public static readonly DependencyProperty KeysProperty =
            DependencyProperty.Register(
                nameof(Keys),
                typeof(ObservableCollection<KeyComboItem>),
                typeof(KeyCombination),
                new PropertyMetadata(null)
            );

        public string ResultText
        {
            get => (string)GetValue(ResultTextProperty);
            set => SetValue(ResultTextProperty, value);
        }

        public static readonly DependencyProperty ResultTextProperty =
            DependencyProperty.Register(
                nameof(ResultText),
                typeof(string),
                typeof(KeyCombination),
                new PropertyMetadata(string.Empty)
            );
        public bool ShowPluses
        {
            get => (bool)GetValue(ShowPlusesProperty);
            set => SetValue(ShowPlusesProperty, value);
        }

        public static readonly DependencyProperty ShowPlusesProperty =
            DependencyProperty.Register(
                nameof(ShowPluses),
                typeof(bool),
                typeof(KeyCombination),
                new PropertyMetadata(true));
        public KeyCombination()
        {
            InitializeComponent();
            Keys = [];
        }
    }
}
