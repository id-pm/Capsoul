using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Controls
{
   public partial class Ico : UserControl
    {
        
        public Ico()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(string), typeof(Ico),
                new PropertyMetadata(null, OnValueChanged));

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(object), typeof(Ico));

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.Register(nameof(IconSize), typeof(double), typeof(Ico),
                new PropertyMetadata(24.0));

        public string Value
        {
            get => (string)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public object Icon
        {
            get => GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Ico ico || e.NewValue is not string key)
                return;
            // Перевірка чи ми в design-time режимі
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(d))
            {
                // Fallback для дизайнера
                ico.Icon = CreateDesignTimeIcon(key);
                return;
            }

            try
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri($"pack://application:,,,/Resources/{GetIconsFile()}", UriKind.Absolute)
                };

                if (dict[key] is Canvas canvas)
                {
                    var cloned = CloneElement(canvas);
                    ico.Icon = cloned;
                }
            }
            catch (Exception ex)
            {
                // Краще логування помилок
                System.Diagnostics.Debug.WriteLine($"Icon load error for key '{key}': {ex.Message}");
                ico.Icon = CreateFallbackIcon(key);
            }
        }
        private static UIElement CreateDesignTimeIcon(string key)
        {
            // Простий placeholder для дизайнера
            var textBlock = new TextBlock
            {
                Text = key ?? "📷",
                FontSize = 16,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = System.Windows.Media.Brushes.Aqua
            };
            var dict = new ResourceDictionary
            {
                Source = new Uri(Path.Combine(Directory.GetCurrentDirectory(), Assembly.GetExecutingAssembly().GetName().Name, "Resources", GetIconsFile()))
            };
            if (dict[key] is Canvas canvas)
            {
                var cloned = CloneElement(canvas);
                return cloned;
            }
            return textBlock;
        }

        private static UIElement CreateFallbackIcon(string key)
        {
            var border = new Border
            {
                Background = System.Windows.Media.Brushes.LightGray,
                Child = new TextBlock
                {
                    Text = "❌",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            return border;
        }
        private static UIElement CloneElement(UIElement original)
        {
            if (original == null) return null;

            string xaml = System.Windows.Markup.XamlWriter.Save(original);
            using var stringReader = new System.IO.StringReader(xaml);
            using var xmlReader = System.Xml.XmlReader.Create(stringReader);
            return (UIElement)System.Windows.Markup.XamlReader.Load(xmlReader);
        }
        private static string GetIconsFile()
        {
            return "ColorsIco.xaml";
        }
    }
}
