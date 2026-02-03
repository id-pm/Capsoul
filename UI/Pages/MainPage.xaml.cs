using Capsoul.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Capsoul.UI.Pages
{
    /// <summary> Interaction logic for MainPage.xaml </summary>

    [MenuPage("About", Panel = 1)]
    public partial class MainPage : Page, ITutorialProvider
    {
        public ObservableCollection<ContactInfo> Contacts { get; } =
        [
            new() { Icon="Email", Text="support@lingy.com", Url="mailto:support@lingy.com" },
            new() { Icon="Telegram", Text="@CapsoulBot", Url="" },
            new() { Icon="Github", Text="github.com/Capsoul", Url="", UseForegroundBrush = true},
            new() { Icon="Discord", Text="github.com/Capsoul", Url="" },
        ];

        public MainPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        public IReadOnlyList<TutorialStep> BuildTutorial()
        {
            return
            [

            ];
        }

        private void ContactButton_Click(object sender, RoutedEventArgs e)
        {
            var contact = (sender as Button).DataContext as ContactInfo;
            try
            {
                Process.Start(new ProcessStartInfo(contact.Url) { UseShellExecute = true });
            }
            catch {}
        }
    }
}
