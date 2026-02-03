using Capsoul.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using static Capsoul.Win32.Keyboard;
using static Capsoul.Win32.WindowApi;
using BD = Capsoul.Services.BindDictionaryService;

namespace Capsoul.Services;

public record LayoutPairs(string BaseLayoutISO, int BaseLayoutIndex, string СompareLayoutISO, int СompareLayoutIndex);
public readonly record struct KeyInfo(IntPtr Hkl, uint Vk, bool Shift);
internal sealed record LayoutInfo(string ISO, string Name, string KLID, HashSet<char> Letters);
internal partial class KeyboardLayoutNormalizerService : IAppService
{
    private static Dictionary<KeyInfo, char> _main;
    private static Dictionary<IntPtr, IReadOnlyDictionary<char, KeyInfo>> _reversePerLayout;
    private static Dictionary<IntPtr, LayoutInfo> _layoutInfo;

    private static IntPtr[] _layouts;

    [GeneratedRegex(@"\s*\(.*?\)")]
    private static partial Regex MyRegex();

    public bool IsRunning { get; private set; }
    public async Task StartAsync(CancellationToken token = default)
    {
        if (IsRunning) return;
        await InitAsync();
        IsRunning = true;
    }

    public async Task StopAsync(CancellationToken token = default)
    {
        IsRunning = false;
        return;
    }
    public static async Task InitAsync()
    {
        int count = GetKeyboardLayoutList(0, null!);
        _layouts = new IntPtr[count];
        _ = GetKeyboardLayoutList(count, _layouts);
        await Task.Run(BuildLayoutMaps);
    }

    public static ObservableCollection<LayoutPairs> GetLayoutPairs()
    {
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
                        _layoutInfo[keys[i]].Name, i,
                        _layoutInfo[keys[j]].Name, j)
                    );
                }
            }
        }
        return layoutPairs;
    }
    public static void AddKeysInLayout(List<LayoutDifferenceEntry> missing, AdditionKeysMethod additionKeysMethod)
    { 
        if(additionKeysMethod == AdditionKeysMethod.Alt) 
            AppState.Instance.AltMode = true;

        foreach (var key in missing)
        {
            var bind = BD.Instance.FirstOrDefault(x => x.KeyCode == key.VkCode);
            if (bind != null)
            {
                if (additionKeysMethod == AdditionKeysMethod.Alt)
                    BD.Instance.Update((int)key.VkCode, alt: key.Symbol.ToString());
                else
                    BD.Instance.Update((int)key.VkCode, main: key.Symbol.ToString());
            }
            else
            {
                BD.Instance.Add((int)key.VkCode, new TextPair(key.Symbol.ToString(), ""));
            }
        }
    }
    public static void DeleteLayout(int index)
    {
        IntPtr hkl = _layouts[index];

        if (hkl == GetKeyboardLayout(0))
        {
            ActivateKeyboardLayout(_layouts.FirstOrDefault(x => x != hkl), 0);
        }
        UnloadKeyboardLayout(hkl);

        KeyboardRemover.DeepRemoveLayout(_layoutInfo[hkl].KLID);

        _ = InitAsync();
    }
    public static string? GetExactKeyboardLayoutName(IntPtr hkl)
    {
        ActivateKeyboardLayout(hkl, 0);
        StringBuilder nameContainer = new(9);
        GetKeyboardLayoutName(nameContainer);
        string klid = nameContainer.ToString();
        string hklPath = $@"System\CurrentControlSet\Control\Keyboard Layouts\{klid}";
        using var key = Registry.LocalMachine.OpenSubKey(hklPath);
        string? name = key.GetValue("Layout Text") as string;
        if (!string.IsNullOrEmpty(name))
        {
            return MyRegex().Replace(name, "").Trim();
        }
        return null; 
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

    public static List<(string Iso, string Text)> DetectLanguageGroups(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return [];

        var scores = new Dictionary<IntPtr, int>();

        foreach (var (hkl, info) in _layoutInfo)
        {
            int score = input.Count(c => info.Letters.Contains(char.ToLowerInvariant(c)));
            scores[hkl] = score;
        }

        var best = scores.MaxBy(x => x.Value).Key;
        var result = new Dictionary<string, List<string>>();

        foreach (var (hkl, _) in scores)
        {
            var translated = TranslatePerLayout(input, best, hkl);

            if (!result.TryGetValue(translated, out var list))
                result[translated] = list = [];

            list.Add(_layoutInfo[hkl].ISO);
        }

        return [.. result.Select(x => (string.Join(",", x.Value.Distinct()), x.Key))];
    }

    private static string TranslatePerLayout(
        string input,
        IntPtr sourceLayout,
        IntPtr targetLayout)
    {
        if (!_reversePerLayout.TryGetValue(sourceLayout, out var reverse))
            return input;

        var sb = new StringBuilder(input.Length);

        foreach (char c in input)
        {
            if (reverse.TryGetValue(c, out var info))
            {
                var mapped = new KeyInfo(targetLayout, info.Vk, info.Shift);

                if (_main.TryGetValue(mapped, out var translated))
                    sb.Append(translated);
                else
                    sb.Append(c);
            }
            else
            {
                sb.Append(c);
            }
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
        var main = new Dictionary<KeyInfo, char>(4096);
        var reversePerLayout = new Dictionary<IntPtr, IReadOnlyDictionary<char, KeyInfo>>();
        var layoutInfo = new Dictionary<IntPtr, LayoutInfo>();

        foreach (var hkl in _layouts)
        {
            var reverse = new Dictionary<char, KeyInfo>(512);

            byte[] normal = new byte[256];
            byte[] shift = new byte[256];

            GetKeyboardState(normal);
            Array.Copy(normal, shift, 256);
            shift[0x10] = 0x80;

            for (uint vk = 0; vk <= 0xFF; vk++)
            {
                if (TryGetChar(vk, normal, hkl, out var c1))
                    reverse.TryAdd(c1, new KeyInfo(hkl, vk, false));

                if (TryGetChar(vk, shift, hkl, out var c2))
                    reverse.TryAdd(c2, new KeyInfo(hkl, vk, true));
            }

            foreach (var kv in reverse)
                main[kv.Value] = kv.Key;

            string iso = GetISOLanguage(hkl) ?? "??";

            ActivateKeyboardLayout(hkl, 0);
            StringBuilder nameContainer = new(9);
            GetKeyboardLayoutName(nameContainer);
            string klid = nameContainer.ToString();

            string hklPath = $@"System\CurrentControlSet\Control\Keyboard Layouts\{klid}";
            using var key = Registry.LocalMachine.OpenSubKey(hklPath);
            string name = key.GetValue("Layout Text") as string;

            string shortName = MyRegex().Replace(name, "").Trim();

            layoutInfo[hkl] = new LayoutInfo(iso, shortName, klid, [.. reverse.Keys]);

            reversePerLayout[hkl] = reverse;
        }

        _main = main;
        _reversePerLayout = reversePerLayout;
        _layoutInfo = layoutInfo;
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
            _ = ToUnicodeEx(vk, 0, new byte[256], sb, sb.Capacity, 0, hkl);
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
}

public static class KeyboardRemover
{
    public static void DeepRemoveLayout(string klid)
    {

        string targetKlid = klid;
        try
        {
            using (var subKey = Registry.CurrentUser.OpenSubKey(@"Keyboard Layout\Substitutes"))
            {
                if (subKey != null)
                {
                    var valueNames = subKey.GetValueNames();
                    foreach (var name in valueNames)
                    {
                        if (subKey.GetValue(name)?.ToString().Equals(klid, StringComparison.OrdinalIgnoreCase) == true)
                        {
                            targetKlid = name.ToString();
                            break;
                        }
                    }
                }
            }
        }
        catch
        {

        }
        if (App.IsAdministrator())
        {
            RemoveLayoutInRegistry(targetKlid, targetKlid != klid);
            return;
        }
        else
        {
            App.RunAdminWorker(targetKlid, targetKlid != klid);
        }

    }
    public static void RemoveLayoutInRegistry(string klid, bool withSubstitutes)
    {
        if (withSubstitutes)
        {
            RemoveSubstitutes(Registry.CurrentUser, @"Keyboard Layout\Substitutes", klid);
            RemoveSubstitutes(Registry.Users, @".DEFAULT\Keyboard Layout\Substitutes", klid);
        }
        RemoveAndRepairPreload(Registry.CurrentUser, @"Keyboard Layout\Preload", klid);
        RemoveAndRepairPreload(Registry.Users, @".DEFAULT\Keyboard Layout\Preload", klid);
        
        DeepCleanUserProfile(klid);

        RefreshSystemCache();
    }
    private static void DeepCleanUserProfile(string targetKlid)
    {
        const string userProfilePath = @"Control Panel\International\User Profile";
        using var rootKey = Registry.CurrentUser.OpenSubKey(userProfilePath, true);
        if (rootKey == null) return;

        foreach (string langTag in rootKey.GetSubKeyNames())
        {
            using var langKey = rootKey.OpenSubKey(langTag, true);
            if (langKey == null) continue;

            var valueNames = langKey.GetValueNames();
            foreach (var name in valueNames)
            {
                if (name.Contains(targetKlid, StringComparison.OrdinalIgnoreCase))
                {
                    langKey.DeleteValue(name);
                }
            }

            var remainingLayouts = langKey.GetValueNames()
                .Where(n => n.Contains(':'))
                .ToList();

            if (remainingLayouts.Count == 0)
            {
                langKey.Close();
                rootKey.DeleteSubKeyTree(langTag);

                RemoveLanguageFromGlobalList(rootKey, langTag);
            }
        }
    }

    private static void RemoveLanguageFromGlobalList(RegistryKey rootKey, string langTag)
    {
        if (rootKey.GetValue("Languages") is string[] languages)
        {
            var newLanguages = languages.Where(l => !l.Equals(langTag, StringComparison.OrdinalIgnoreCase)).ToArray();
            rootKey.SetValue("Languages", newLanguages, RegistryValueKind.MultiString);
        }
    }
    private static void RemoveSubstitutes(RegistryKey root, string path, string klid)
    {
        using var subKey = root.OpenSubKey(path, true);
        object directSubstitute = subKey.GetValue(klid);
        if (directSubstitute != null)
        {
            subKey.DeleteValue(klid, false);
        }
    }
    public static void RefreshSystemCache()
    {
        SendMessage((IntPtr)HWND_BROADCAST, WM_SETTINGCHANGE, IntPtr.Zero, Marshal.StringToHGlobalAnsi("Keyboard Layout"));

        SystemParametersInfo(SPI_SETDEFAULTINPUTLANG, 0, IntPtr.Zero, SPIF_SENDWININICHANGE);
    }
    private static void RemoveAndRepairPreload(RegistryKey root, string path, string klid)
    {
        using (RegistryKey key = root.OpenSubKey(path, true))
        {
            if (key == null) return;

            string valueNameToRemove = null;
            var names = key.GetValueNames();

            foreach (var name in names)
            {
                string val = key.GetValue(name)?.ToString();
                if (string.Equals(val, klid, StringComparison.OrdinalIgnoreCase))
                {
                    valueNameToRemove = name;
                    break;
                }
            }

            if (valueNameToRemove != null)
            {
                key.DeleteValue(valueNameToRemove);
                RepairSequence(key);
            }
        }
        SendMessage((IntPtr)HWND_BROADCAST, WM_SETTINGCHANGE, IntPtr.Zero, IntPtr.Zero);
    }

    private static void RepairSequence(RegistryKey key)
    {
        var values = key.GetValueNames()
            .Where(n => int.TryParse(n, out _))
            .Select(n => new { Name = n, Index = int.Parse(n), Value = key.GetValue(n) })
            .OrderBy(x => x.Index)
            .ToList();

        foreach (var v in values)
        {
            key.DeleteValue(v.Name);
        }

        for (int i = 0; i < values.Count; i++)
        {
            key.SetValue((i + 1).ToString(), values[i].Value);
        }
    }
}
