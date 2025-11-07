using Lingy.Models;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Threading;
using System.Windows;
using WPFLocalizeExtension.Engine;
using WPFLocalizeExtension.Extensions;
using WPFLocalizeExtension.Providers;

namespace Lingy
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private const string MutexName = @"Global\LingySingleton";
        private const string PipeName = "LingyPipe";
        private static Mutex _mutex;
        protected override async void OnStartup(StartupEventArgs e)
        {
            DependencyObject dependency = new();
            LocalizeDictionary.Instance.Culture = new CultureInfo("uk");
            ResxLocalizationProvider.SetDefaultAssembly(dependency, "Lingy");
            ResxLocalizationProvider.SetDefaultDictionary(dependency, "Resources.Strings");
            LocalizeDictionary.Instance.MissingKeyEvent += (s, e) =>
            {
                Debug.WriteLine($"Missing key: {e.Key}");
                e.MissingKeyResult = $"[{e.Key}]";
            };
#if DEBUG
            ShutdownMode = ShutdownMode.OnMainWindowClose;
#else
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
#endif
            //new TextSnippetWindow().ShowPopup();
            //Current.MainWindow = new MainWindow();
            //Current.MainWindow.Show();
            //return;

            if (!StartSingleInstanceCheck()) return;

            base.OnStartup(e);

            StartPipeServer();
          
            var dictionary = new System.Collections.Generic.Dictionary<Key, string>
            {
                { Key.S,    "ы" },
                { Key.Oem3, "ё" },
                { Key.Oem6, "ъ" },
                { Key.Oem7, "э" },
            };
            ServiceManager.Register(new LayoutNormalizerService());
            ServiceManager.Register(new HookService(dictionary));
            await ServiceManager.StartAllAsync();

            if (!e.Args.Contains("--silent"))
            {
                Current.MainWindow = new MainWindow();
                Current.MainWindow.Show();
                return;
            }
        }

        private bool StartSingleInstanceCheck()
        {
            bool isNewInstance;
            try
            {
                _mutex = new Mutex(initiallyOwned: true, name: MutexName, createdNew: out isNewInstance);
            }
            catch (UnauthorizedAccessException)
            {
                isNewInstance = false;
            }
            if (!isNewInstance)
            {
                try
                {
                    using (var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out))
                    {
                        client.Connect(200);
                        using var writer = new StreamWriter(client);
                        writer.WriteLine("activate");
                    }
                }
                catch {}
                Shutdown();
            }
            return isNewInstance;
        }
        private void StartPipeServer()
        {
            var thread = new Thread(() =>
            {
                while (true)
                {
                    try
                    {
                        using (var server = new NamedPipeServerStream(PipeName, PipeDirection.In))
                        {
                            server.WaitForConnection();
                            using var reader = new StreamReader(server);
                            var command = reader.ReadLine();
                            if (command == "activate")
                            {
                                Current.Dispatcher.Invoke(() =>
                                {
                                    if (Current.MainWindow != null)
                                    {
                                        var wnd = Current.MainWindow;
                                        if (wnd.WindowState == WindowState.Minimized)
                                            wnd.WindowState = WindowState.Normal;
                                        if (!wnd.IsVisible)
                                            wnd.Show();
                                        wnd.Activate();
                                        wnd.Topmost = true;
                                        wnd.Topmost = false;
                                    }
                                    else
                                    {
                                        Current.MainWindow = new MainWindow();
                                        Current.MainWindow.Show();
                                    }
                                });
                            }
                        }
                    }
                    catch
                    {
                        Thread.Sleep(200);
                    }
                }
            });

            thread.IsBackground = true;
            thread.Start();
        }
        protected override async void OnExit(ExitEventArgs e)
        {
            await ServiceManager.StopAllAsync();
            AppState.Instance.SaveSettings();
            base.OnExit(e);
        }
    }
}