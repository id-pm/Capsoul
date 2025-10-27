using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lingy
{
    public struct KeyInfo : IEquatable<KeyInfo>
    {
        public IntPtr Hkl;
        public uint Vk;
        public bool Shift;

        public KeyInfo(IntPtr hkl, uint vk, bool shift)
        {
            Hkl = hkl;
            Vk = vk;
            Shift = shift;
        }

        public bool Equals(KeyInfo other) => Hkl == other.Hkl && Vk == other.Vk && Shift == other.Shift;
        public override bool Equals(object obj) => obj is KeyInfo other && Equals(other);
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Hkl.GetHashCode();
                hash = hash * 23 + Vk.GetHashCode();
                hash = hash * 23 + Shift.GetHashCode();
                return hash;
            }
        }

    }
    internal class LayoutNormalizerService : IAppService
    {
        private static Dictionary<KeyInfo, char>? _main;
        private static Dictionary<IntPtr, Dictionary<char, KeyInfo>>? _reversePerLayout;
        private static Dictionary<IntPtr, (HashSet<char> Letters, string ISO)>? _layoutInfo;
        private static IntPtr[]? _layouts;
        public async Task StartAsync(CancellationToken token = default)
        {
            if (IsRunning) return;
            await InitAsync();
            IsRunning = true;
        }

        public Task StopAsync(CancellationToken token = default)
        {
            IsRunning = false;
            return Task.CompletedTask;
        }
        public bool IsRunning { get; private set; }
        public static async Task InitAsync()
        {
            int count = GetKeyboardLayoutList(0, null!);
            _layouts = new IntPtr[count];
            GetKeyboardLayoutList(count, _layouts);
            await Task.Run(BuildLayoutMaps);
        }

        public static List<(string, string)> DetectLanguageGroups(string input)
        {
            if (string.IsNullOrEmpty(input))
                return new List<(string, string)>();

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

            foreach (var item in scored)
            {
                var currentLayout = _layouts[item.index];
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

            foreach (var item in scored)
            {
                var currentLayout = _layouts[item.index];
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
            StringBuilder sb = new StringBuilder(10);

            int ret = GetLocaleInfo((uint)langId, LOCALE_SISO639LANGNAME, sb, sb.Capacity);
            if (ret > 0)
                return sb.ToString();
            else
                return null!;
        }

        private static void BuildLayoutMaps()
        {
            _main = new Dictionary<KeyInfo, char>();
            _reversePerLayout = new Dictionary<IntPtr, Dictionary<char, KeyInfo>>();
            _layoutInfo = new Dictionary<IntPtr, (HashSet<char> Letters, string ISO)>();

            byte[] keyState = new byte[256];

            foreach (var hkl in _layouts!)
            {
                var reverse = new Dictionary<char, KeyInfo>();


                for (uint vk = 0; vk <= 0xFF; vk++)
                {
                    StringBuilder buff = new StringBuilder(2);

                    GetKeyboardState(keyState);
                    int ret = ToUnicodeEx(vk, 0, keyState, buff, buff.Capacity, 0, hkl);
                    if (ret > 0 && buff.Length > 0)
                    {
                        var keyInfo = new KeyInfo(hkl, vk, false);
                        _main[keyInfo] = buff[0];
                        if (!reverse.ContainsKey(buff[0])) reverse[buff[0]] = keyInfo;
                    }

                    GetKeyboardState(keyState);
                    keyState[0x10] = 0x80; // VK_SHIFT
                    buff.Clear();
                    ret = ToUnicodeEx(vk, 0, keyState, buff, buff.Capacity, 0, hkl);
                    if (ret > 0 && buff.Length > 0)
                    {
                        var keyInfo = new KeyInfo(hkl, vk, true);
                        _main[keyInfo] = buff[0];
                        if (!reverse.ContainsKey(buff[0])) reverse[buff[0]] = keyInfo;
                    }
                }
                _reversePerLayout[hkl] = reverse;
                var chars = new HashSet<char>(_reversePerLayout[hkl].Keys);
                string iso = GetISOLanguage(hkl) ?? "??";
                _layoutInfo[hkl] = (chars, iso);
            }
        }
        #region DLL
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern int GetLocaleInfo(uint Locale, uint LCType, StringBuilder lpLCData, int cchData);

        const uint LOCALE_SISO639LANGNAME = 0x59;

        [DllImport("user32.dll")]
        static extern int GetKeyboardLayoutList(int nBuff, [Out] IntPtr[] lpList);

        [DllImport("user32.dll")]
        static extern int ToUnicodeEx(
            uint wVirtKey,
            uint wScanCode,
            byte[] lpKeyState,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pwszBuff,
            int cchBuff,
            uint wFlags,
            IntPtr dwhkl);

        [DllImport("user32.dll")]
        static extern bool GetKeyboardState(byte[] lpKeyState);


        #endregion
    }
}
