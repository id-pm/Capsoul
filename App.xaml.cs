using System;
using Capsoul.Services;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Capsoul
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private const string MutexName = @"Global\CapsoulSingleton";
        private const string PipeName = "CapsoulPipe";
        private static Mutex _mutex;

        private CancellationTokenSource _pipeCts = null!;
        private Task _pipeTask = null!;

        protected override async void OnStartup(StartupEventArgs e)
        {
#if DEBUG
            ShutdownMode = ShutdownMode.OnMainWindowClose;
#else
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
#endif

            if (e.Args.Length == 3 && e.Args[0] == "--admin-delete")
            {
                MessageBox.Show(IsAdministrator().ToString());
                string klid = e.Args[1];
                if (!bool.TryParse(e.Args[2], out bool withSub)) withSub = false;
                try
                {
                    KeyboardRemover.RemoveLayoutInRegistry(klid, withSub);
                    MessageBox.Show("GG");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    Debug.WriteLine($"Admin worker error: {ex}");
                }
                Shutdown();
                return;
            }

            if (!StartSingleInstanceCheck()) return;

            base.OnStartup(e);

            _pipeCts = new CancellationTokenSource();
            _pipeTask = RunPipeServerAsync(_pipeCts.Token);


            var hook = new HookService();
            ServiceManager.Register(new LocalizationService());
            ServiceManager.Register(new BindDictionaryService());
            ServiceManager.Register(new FullscreenMonitorService());
            ServiceManager.Register(new KeyboardLayoutNormalizerService());
            ServiceManager.Register(hook);
            ServiceManager.Register(new BindingService(hook));
            ServiceManager.Register(new TransliterationService(hook));
            ServiceManager.Register(new SnippetPanelService(hook));
            //ServiceManager.Register(new TrayService());

            await ServiceManager.StartAllAsync();

            Current.MainWindow = new MainWindow();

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
                    var command = await reader.ReadLineAsync(token);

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
            AppState.SaveSettings();

            base.OnExit(e);
        }
        public static void RunAdminWorker(string klid, bool withSubs)
        {
            var exeName = Environment.ProcessPath;
            var startInfo = new ProcessStartInfo
            {
                FileName = exeName,
                Arguments = $"--admin-delete {klid} {withSubs}",
                Verb = "runas",
                UseShellExecute = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            try
            {
                var proc = Process.Start(startInfo);
                proc.WaitForExit();
            }
            catch{}
        }
        public static bool IsAdministrator()
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
    }
}