using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

namespace Lingy
{
    public static class ClipboardHelper
    {
        [DllImport("user32.dll")] static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);
        const int KEYEVENTF_KEYUP = 0x02; const byte VK_CONTROL = 0x11; const byte VK_C = 0x43; const byte VK_V = 0x56;
        public static string GetSelectedTextSafe()
        {
            string result = null!;

            Thread staThread = new(() =>
            {
                try
                {
                    IDataObject backup = BackupClipboard();
                    var t = Clipboard.GetText();
                    keybd_event(VK_CONTROL, 0, 0, 0);
                    keybd_event(VK_C, 0, 0, 0);
                    keybd_event(VK_C, 0, KEYEVENTF_KEYUP, 0);
                    keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, 0);
                    bool ok = SpinWait.SpinUntil(() => Clipboard.GetText() != t, 500);
                    if (ok)
                        result = Clipboard.GetText();
                    Clipboard.SetDataObject(backup, true);
                } catch { }
            });
            staThread.SetApartmentState(ApartmentState.STA);
            staThread.Start();
            staThread.Join();
            return result;
        }
        private static IDataObject BackupClipboard()
        {
            IDataObject original = Clipboard.GetDataObject();
            if (original == null) return null;

            DataObject copy = new DataObject();

            foreach (string format in original.GetFormats())
            {
                try
                {
                    object data = original.GetData(format);
                    if (data != null)
                        copy.SetData(format, data);
                }
                catch{}
            }

            return copy;
        }

        public static void EnterText(string text)
        {
            Thread staThread = new Thread(() =>
            {
                try
                {
                    IDataObject backup = BackupClipboard();
                    Clipboard.SetText(text);
                    SpinWait.SpinUntil(() => Clipboard.GetText() == text, 500);
                    keybd_event(VK_CONTROL, 0, 0, 0);
                    keybd_event(VK_V, 0, 0, 0);
                    keybd_event(VK_V, 0, KEYEVENTF_KEYUP, 0);
                    keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, 0);
                    Thread.Sleep(500);
                    Clipboard.SetDataObject(backup, true);
                }
                catch { }
            });
            staThread.SetApartmentState(ApartmentState.STA);
            staThread.Start();
            staThread.Join();
        }
    }
}
