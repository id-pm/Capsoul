using System;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using Lingy.UI.Adorners;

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

        private CancellationTokenSource _pipeCts = null!;
        private Task _pipeTask = null!;

        public static OverlayAdorner _overlay;

        protected override async void OnStartup(StartupEventArgs e)
        {
#if DEBUG
            ShutdownMode = ShutdownMode.OnMainWindowClose;
#else
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
#endif

            if (!StartSingleInstanceCheck()) return;

            base.OnStartup(e);

            _pipeCts = new CancellationTokenSource();
            _pipeTask = RunPipeServerAsync(_pipeCts.Token);

            ServiceManager.Register(new KeyboardLayoutNormalizerService());
            ServiceManager.Register(new HookService());
            ServiceManager.Register(new FullscreenMonitorService());

            await ServiceManager.StartAllAsync();

            Current.MainWindow = new MainWindow();
            Loc.SetLanguage(AppState.Instance.Lang);
            ThemeManager.ApplyTheme(AppState.Instance.Theme);

            if (!e.Args.Contains("--silent"))
                Current.MainWindow.Show();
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

        private async Task RunPipeServerAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    using var server = new NamedPipeServerStream(
                        PipeName,
                        PipeDirection.In,
                        1,
                        PipeTransmissionMode.Message,
                        PipeOptions.Asynchronous
                    );

                    await server.WaitForConnectionAsync(token);
                    using var reader = new StreamReader(server);
                    var command = await reader.ReadLineAsync();

                    if (command == "activate")
                    {
                        await Dispatcher.InvokeAsync(HandleActivate);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch
                {
                    await Task.Delay(200, token);
                }
            }
        }
        private void HandleActivate()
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
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            _pipeCts?.Cancel();

            try
            {
                await _pipeTask;
            }
            catch { }

            await ServiceManager.StopAllAsync();
            AppState.Instance.SaveSettings();

            base.OnExit(e);
        }
    }
}