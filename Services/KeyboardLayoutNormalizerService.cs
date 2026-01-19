using Lingy.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using static Lingy.Win32;

namespace Lingy
{
    public record LayoutPairs(string BaseLayoutISO, int BaseLayoutIndex, string СompareLayoutISO, int СompareLayoutIndex);
    internal class KeyboardLayoutNormalizerService : IAppService
    {
        private static Dictionary<KeyInfo, char> _main;
        private static Dictionary<IntPtr, Dictionary<char, KeyInfo>> _reversePerLayout;
        private static Dictionary<IntPtr, (HashSet<char> Letters, string ISO)> _layoutInfo;
        private static IntPtr[] _layouts;
        public record LayoutDetectionResult(string IsoCodes, string TranslatedText, int Score);
        public bool IsRunning { get; private set; }
        public async Task StartAsync(CancellationToken token = default)
        {
            if (IsRunning) return;
            await InitAsync();
            IsRunning = true;
            GetExactKeyboardLayoutName();
        }

        public Task StopAsync(CancellationToken token = default)
        {
            IsRunning = false;
            return Task.CompletedTask;
        }
        public static async Task InitAsync()
        {
            int count = GetKeyboardLayoutList(0, null!);
            _layouts = new IntPtr[count];
            GetKeyboardLayoutList(count, _layouts);
            await Task.Run(BuildLayoutMaps);
        }

        public static ObservableCollection<LayoutPairs> GetLayoutPairs()
        {

            //var missing = GetMissingLowerSymbols("ru", "uk");
            //foreach (var key in missing)
            //{
            //    var bind = AppState.Bindings.FirstOrDefault(x => x.KeyCode == key.VkCode);
            //    if (bind != null)
            //    {
            //        if (string.IsNullOrEmpty(bind.Text))
            //            bind.Text = key.Symbol.ToString();
            //        else
            //            bind.AltText = key.Symbol.ToString();
            //    }
            //    else
            //    {
            //        //AppState.Bindings.Add(new KeyTextBinding((int)key.VkCode, key.Symbol.ToString()));
            //    }
            //}
            ////AppState.SaveBindingsCollection();
            //return;

            var layoutPairs = new ObservableCollection<LayoutPairs>();
            var keys = _layoutInfo.Keys.ToArray();
            for (int i = 0; i < keys.Length; i++)
            {
                for (int j = i + 1; j < keys.Length; j++)
                {
                    var a = _layoutInfo[keys[i]].Letters;
                    var b = _layoutInfo[keys[j]].Letters;
                    double similarity = ComputeJaccard(a, b);
                    if (similarity > 0.7)
                    {
                        layoutPairs.Add(new(
                            _layoutInfo[keys[i]].ISO.ToUpper(), i,
                            _layoutInfo[keys[j]].ISO.ToUpper(), j)
                        );
                    }
                }
            }
            return layoutPairs;
        }
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        static extern uint GetWindowThreadProcessId(IntPtr hwnd, IntPtr lpdwProcessId);
        [DllImport("user32.dll")]
        static extern IntPtr GetKeyboardLayout(uint idThread);
        public static string GetExactKeyboardLayoutName()
        {
           

            IntPtr foregroundHWnd = GetForegroundWindow();
            uint threadId = GetWindowThreadProcessId(foregroundHWnd, IntPtr.Zero);
            IntPtr activeHkl = GetKeyboardLayout(threadId);

            // Щоб дізнатися назву "Tatar" чи "Enhanced", нам потрібно 
            // тимчасово перевірити цей HKL у нашому потоці
            IntPtr oldHkl = ActivateKeyboardLayout(activeHkl, 0);

            StringBuilder nameContainer = new StringBuilder(9);
            GetKeyboardLayoutName(nameContainer);

            // Повертаємо попередню розкладку нашому потоку
            ActivateKeyboardLayout(oldHkl, 0);

            string klid = nameContainer.ToString();
            string hklPath = $@"System\CurrentControlSet\Control\Keyboard Layouts\{klid}";
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(hklPath))
            {
                if (key != null)
                {
                    return key.GetValue("Layout Text")?.ToString() ?? "Unknown";
                }
            }

            return $"Unknown";
        }
        private static double ComputeJaccard(HashSet<char> a, HashSet<char> b)
        {
            if (a == null || b == null)
                return 0.0;

            if (a.Count == 0 && b.Count == 0)
                return 1.0;

            int intersectionCount = a.Intersect(b).Count();
            int unionCount = a.Union(b).Count();

            if (unionCount == 0)
                return 0.0;

            return (double)intersectionCount / unionCount;
        }

        public static List<LayoutDifferenceEntry> GetMissingLowerSymbols(int mainLayoutIndex, int compareLayoutIndex)
        {
            var baseLayout = _layouts[mainLayoutIndex];
            var compareLayout = _layouts[compareLayoutIndex];

            var baseReverse = _reversePerLayout[baseLayout];
            var compareReverse = _reversePerLayout[compareLayout];

            var diff = new List<LayoutDifferenceEntry>();

            foreach (var kvp in compareReverse)
            {
                char c = kvp.Key;
                KeyInfo info = kvp.Value;

                if (baseReverse.ContainsKey(c) || !IsPrintable(c) || info.Shift)
                    continue;

                diff.Add(new LayoutDifferenceEntry
                {
                    Symbol = c,
                    VkCode = info.Vk
                });
            }

            return [.. diff.OrderBy(d => d.Symbol)];
        }

        private static bool IsPrintable(char c)
        {
            return char.IsLetterOrDigit(c) || char.IsPunctuation(c) || char.IsSymbol(c);
        }

        public static bool SetLayoutByIso(string iso)
        {
            var entry = _layoutInfo.FirstOrDefault(x => x.Value.ISO.Equals(iso, StringComparison.OrdinalIgnoreCase));

            if (entry.Key == IntPtr.Zero)
                return false;

            IntPtr hWnd = GetForegroundWindow();
            if (hWnd == IntPtr.Zero)
                return false;

            SendMessage(hWnd, WM_INPUTLANGCHANGEREQUEST, IntPtr.Zero, entry.Key);
            return true;
        }
        public static ObservableCollection<KeyboardLayoutItem> GetAvailableLayouts()
        {
            var list = new ObservableCollection<KeyboardLayoutItem>();
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Keyboard Layouts"))
            {
                foreach (var klid in key.GetSubKeyNames())
                {
                    using (RegistryKey subkey = key.OpenSubKey(klid))
                    {
                        string layoutText = subkey.GetValue("Layout Text") as string;
                        list.Add(new KeyboardLayoutItem
                        {
                            KLID = klid,
                            Name = layoutText,
                            IsSelected = false
                        });
                    }
                }
            }
            return list;
        }

        public static List<(string, string)> DetectLanguageGroups(string input)
        {
            if (string.IsNullOrEmpty(input))
                return [];

            var chars = input.ToLowerInvariant();
            var scored = new List<(int index, int score)>();

#pragma warning disable CS8602 // Dereference of a possibly null reference.
            for (int i = 0; i < _layouts.Length; i++)
            {
                var layout = _layouts[i];
                if (!_layoutInfo.TryGetValue(layout, out var info))
                    continue;

                var letters = info.Letters;
                int score = 0;

                foreach (var c in chars)
                {
                    if (letters.Contains(c))
                        score++;
                }

                scored.Add((i, score));
            }

            if (scored.Count == 0)
                return new List<(string, string)>();

            scored = [.. scored.OrderBy(t => t.score)];

            var best = scored.Last();

            var result = new List<(string, string)>();

            var dict = new Dictionary<string, List<string>>();

            foreach (var (index, score) in scored)
            {
                var currentLayout = _layouts[index];
                var bestLayout = _layouts[best.index];

                string translated = TranslatePerLayout(input, bestLayout, currentLayout);

                if (!dict.TryGetValue(translated, out var isoList))
                {
                    isoList = new List<string>();
                    dict[translated] = isoList;
                }
                isoList.Add(_layoutInfo[currentLayout].ISO);
            }
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            foreach (var (index, score) in scored)
            {
                var currentLayout = _layouts[index];
                var bestLayout = _layouts[best.index];
                string translated = TranslatePerLayout(input, bestLayout, currentLayout);

                if (dict.TryGetValue(translated, out var isoList))
                {
                    result.Add((string.Join(",", isoList.Distinct()), translated));
                    dict.Remove(translated);
                }
            }
            return result;
        }
        private static string TranslatePerLayout(string input, IntPtr targetLayout, IntPtr newLayout)
        {
            if (!_reversePerLayout!.ContainsKey(targetLayout))
                return input;

            var reverse = _reversePerLayout[targetLayout];
            var sb = new StringBuilder(input.Length);
            foreach (char c in input)
            {
                if (reverse.TryGetValue(c, out KeyInfo keyInfo))
                {
                    keyInfo.Hkl = newLayout;
                    if (_main!.TryGetValue(keyInfo, out char translatedChar))
                        sb.Append(translatedChar);
                    else
                        sb.Append(c);
                }
                else
                    sb.Append(c);
            }
            return sb.ToString();
        }

        static string GetISOLanguage(IntPtr hkl)
        {
            int langId = hkl.ToInt32() & 0xFFFF;
            StringBuilder sb = new(10);

            int ret = GetLocaleInfo((uint)langId, LOCALE_SISO639LANGNAME, sb, sb.Capacity);
            if (ret > 0)
                return sb.ToString();
            else
                return null!;
        }

        private static void BuildLayoutMaps()
        {
            _main = new Dictionary<KeyInfo, char>(capacity: 4096);
            _reversePerLayout = new Dictionary<IntPtr, Dictionary<char, KeyInfo>>();
            _layoutInfo = new Dictionary<IntPtr, (HashSet<char> Letters, string ISO)>();

            if (_layouts == null || _layouts.Length == 0)
                return;

            var reverseMaps = new Dictionary<char, KeyInfo>[_layouts.Length];
            var layoutInfos = new (HashSet<char> Letters, string ISO)[_layouts.Length];

            Parallel.For(0, _layouts.Length, i =>
            {
                var hkl = _layouts[i];
                var reverse = new Dictionary<char, KeyInfo>(capacity: 512);

                byte[] keyStateNormal = new byte[256];
                byte[] keyStateShift = new byte[256];

                GetKeyboardState(keyStateNormal);
                Array.Copy(keyStateNormal, keyStateShift, 256);
                keyStateShift[0x10] = 0x80; // VK_SHIFT

                for (uint vk = 0; vk <= 0xFF; vk++)
                {
                    if (TryGetChar(vk, keyStateNormal, hkl, out char normalChar))
                    {
                        reverse.TryAdd(
                            normalChar,
                            new KeyInfo(hkl, vk, false)
                        );
                    }

                    if (TryGetChar(vk, keyStateShift, hkl, out char shiftChar))
                    {
                        reverse.TryAdd(
                            shiftChar,
                            new KeyInfo(hkl, vk, true)
                        );
                    }
                }

                reverseMaps[i] = reverse;
                layoutInfos[i] = (
                    new HashSet<char>(reverse.Keys),
                    GetISOLanguage(hkl) ?? "??"
                );
            });

            for (int i = 0; i < _layouts.Length; i++)
            {
                var hkl = _layouts[i];
                var reverse = reverseMaps[i];

                foreach (var pair in reverse)
                    _main[pair.Value] = pair.Key;

                _reversePerLayout[hkl] = reverse;
                _layoutInfo[hkl] = layoutInfos[i];
            }
        }

        private static bool TryGetChar(uint vk, byte[] keyState, IntPtr hkl, out char ch)
        {
            ch = '\0';
            if (vk is 0x10 or 0x11 or 0x12 or 0x14 or 0x5B or 0x5C or 0x1B or 0x09)
                return false;

            var sb = new StringBuilder(8);
            int ret = ToUnicodeEx(vk, 0, keyState, sb, sb.Capacity, 0, hkl);

            if (ret == -1)
            {
                ToUnicodeEx(vk, 0, new byte[256], sb, sb.Capacity, 0, hkl);
                return false;
            }

            if (ret <= 0 || sb.Length == 0)
                return false;

            if (ret == 1 && sb.Length > 0)
            {
                ch = sb[0];
                return true;
            }

            if (ret > 1)
            {
                string combined = sb.ToString().Normalize(NormalizationForm.FormC);
                if (combined.Length > 0)
                {
                    ch = combined[0];
                    return true;
                }
            }

            return false;
        }
        public static bool RemoveLayout(IntPtr layoutHandle)
        {
            if (layoutHandle == GetKeyboardLayout(0))
                return false;

            return UnloadKeyboardLayout(layoutHandle);
        }
    }
}
