using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Lingy
{
    public static class ClipboardHelper
    {
        [DllImport("user32.dll")]
        static extern bool OpenClipboard(IntPtr hWndNewOwner);

        [DllImport("user32.dll")]
        static extern bool CloseClipboard();

        [DllImport("user32.dll")]
        static extern bool EmptyClipboard();

        [DllImport("user32.dll")]
        static extern IntPtr SetClipboardData(uint uFormat, IntPtr hMem);

        [DllImport("user32.dll")]
        static extern IntPtr GetClipboardData(uint uFormat);

        [DllImport("user32.dll")]
        static extern bool IsClipboardFormatAvailable(uint format);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GlobalAlloc(uint uFlags, UIntPtr dwBytes);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GlobalLock(IntPtr hMem);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GlobalUnlock(IntPtr hMem);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern UIntPtr GlobalSize(IntPtr hMem);

        [DllImport("user32.dll")]
        static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        private const byte VK_CONTROL = 0x11;
        private const byte VK_V = 0x56;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint GMEM_MOVEABLE = 0x0002;
        private const uint CF_UNICODETEXT = 13;
        private const byte VK_C = 0x43;

        public static void PasteText(string text)
        {
            // 1️⃣ Збереження старого вмісту
            string oldText = null;
            bool hadText = false;

            if (IsClipboardFormatAvailable(CF_UNICODETEXT))
            {
                if (OpenClipboard(IntPtr.Zero))
                {
                    IntPtr handle = GetClipboardData(CF_UNICODETEXT);
                    if (handle != IntPtr.Zero)
                    {
                        IntPtr ptr = GlobalLock(handle);
                        if (ptr != IntPtr.Zero)
                        {
                            int size = (int)GlobalSize(handle);
                            byte[] buffer = new byte[size];
                            Marshal.Copy(ptr, buffer, 0, size);
                            oldText = Encoding.Unicode.GetString(buffer).TrimEnd('\0');
                            hadText = true;
                            GlobalUnlock(handle);
                        }
                    }
                    CloseClipboard();
                }
            }

            SetClipboardTextPrivate(text);

            keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
            keybd_event(VK_V, 0, 0, UIntPtr.Zero);
            Thread.Sleep(30);
            keybd_event(VK_V, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);

            if (hadText)
                SetClipboardTextPrivate(oldText);
            else
            {
                if (OpenClipboard(IntPtr.Zero))
                {
                    EmptyClipboard();
                    CloseClipboard();
                }
            }
        }

        public static string GetSelectedText()
        {
            string oldText = null;
            bool hadText = false;

            if (IsClipboardFormatAvailable(CF_UNICODETEXT))
            {
                if (OpenClipboard(IntPtr.Zero))
                {
                    IntPtr handle = GetClipboardData(CF_UNICODETEXT);
                    if (handle != IntPtr.Zero)
                    {
                        IntPtr ptr = GlobalLock(handle);
                        if (ptr != IntPtr.Zero)
                        {
                            int size = (int)GlobalSize(handle);
                            byte[] buffer = new byte[size];
                            Marshal.Copy(ptr, buffer, 0, size);
                            oldText = Encoding.Unicode.GetString(buffer).TrimEnd('\0');
                            hadText = true;
                            GlobalUnlock(handle);
                        }
                    }
                    CloseClipboard();
                }
            }

            if (OpenClipboard(IntPtr.Zero))
            {
                EmptyClipboard();
                CloseClipboard();
            }

            // 🔹 3️⃣ Емуляція Ctrl+C
            keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
            keybd_event(VK_C, 0, 0, UIntPtr.Zero);
            Thread.Sleep(80); // даємо час додатку помістити текст у буфер
            keybd_event(VK_C, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);

            // 🔹 4️⃣ Читаємо скопійований текст
            string result = null;
            Thread.Sleep(60); // невелика затримка — буфер оновлюється не миттєво

            if (IsClipboardFormatAvailable(CF_UNICODETEXT))
            {
                if (OpenClipboard(IntPtr.Zero))
                {
                    IntPtr handle = GetClipboardData(CF_UNICODETEXT);
                    if (handle != IntPtr.Zero)
                    {
                        IntPtr ptr = GlobalLock(handle);
                        if (ptr != IntPtr.Zero)
                        {
                            int size = (int)GlobalSize(handle);
                            byte[] buffer = new byte[size];
                            Marshal.Copy(ptr, buffer, 0, size);
                            result = Encoding.Unicode.GetString(buffer).TrimEnd('\0');
                            GlobalUnlock(handle);
                        }
                    }
                    CloseClipboard();
                }
            }

            // 🔹 5️⃣ Відновлюємо старий буфер користувача
            if (hadText && oldText != null)
                SetClipboardTextPrivate(oldText);
            else
            {
                if (OpenClipboard(IntPtr.Zero))
                {
                    EmptyClipboard();
                    CloseClipboard();
                }
            }

            return result;
        }

        private static void SetClipboardTextPrivate(string text)
        {
            if (!OpenClipboard(IntPtr.Zero))
                return;

            EmptyClipboard();

            int bytes = (text.Length + 1) * 2;
            IntPtr hGlobal = GlobalAlloc(GMEM_MOVEABLE, (UIntPtr)bytes);
            if (hGlobal == IntPtr.Zero)
            {
                CloseClipboard();
                return;
            }

            IntPtr target = GlobalLock(hGlobal);
            Marshal.Copy(Encoding.Unicode.GetBytes(text + '\0'), 0, target, bytes);
            GlobalUnlock(hGlobal);

            SetClipboardData(CF_UNICODETEXT, hGlobal);
            CloseClipboard();
        }
    }
}
