using Lingy.Models;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Lingy
{
    public class BindDictionary: IEnumerable<KeyTextBinding>
    {
        public record TextPair(string Main, string Alt);
        private Dictionary<int, TextPair> _dict = new();
        private readonly string _filePath;

        private readonly object _lock = new();
        private CancellationTokenSource _saveCts;

        public int SaveDelayMs { get; set; } = 300;

        public BindDictionary(string filePath)
        {
            _filePath = filePath;
            Load();
        }
        private void Load()
        {
            if (!File.Exists(_filePath))
                return;
            try
            {
                var json = File.ReadAllText(_filePath);
                _dict = JsonSerializer.Deserialize<Dictionary<int, TextPair>>(json);

                if (_dict == null)
                {
                    _dict = [];
                    return;
                }
            }
            catch
            {

            }
        }

        public bool TryGetValue(int key, out TextPair value) => _dict.TryGetValue(key, out value);
        public bool TryGetValue(int key, out KeyTextBinding binding)
        {
            if (_dict.TryGetValue(key, out TextPair pair))
            {
                binding = new KeyTextBinding
                {
                    KeyCode = key,
                    Text = pair.Main,
                    AltText = pair.Alt
                };
                return true;
            }

            binding = null;
            return false;
        }

        public bool ContainsKey(int key) =>
            _dict.ContainsKey(key);

        public bool Remove(int key)
        {
            if (!_dict.Remove(key))
                return false;
            ScheduleSave();
            return true;
        }
        public KeyTextBinding Add(int key, TextPair item)
        {
            _dict[key] = item;
            ScheduleSave();
            return new KeyTextBinding
            {
                KeyCode = key,
                Text = _dict[key].Main,
                AltText = _dict[key].Alt
            };
        }
        public TextPair Swap(int key)
        {
            if (_dict.TryGetValue(key, out TextPair pair))
            {
                _dict[key] = pair with { Alt = pair.Main, Main =  pair.Alt };
                ScheduleSave();
                return _dict[key];
            }
            return null;
        }
        public void Swap(int key, out KeyTextBinding binding)
        {
            var pair = Swap(key);
            if (pair != null)
            {
                binding = new KeyTextBinding
                {
                    KeyCode = key,
                    Text = pair.Main,
                    AltText = pair.Alt
                };
            }
            else binding = null;
        }
        private void ScheduleSave()
        {
            lock (_lock)
            {
                _saveCts?.Cancel();
                _saveCts = new CancellationTokenSource();
                var token = _saveCts.Token;

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await Task.Delay(SaveDelayMs, token);
                        if (!token.IsCancellationRequested)
                            Save();
                    }
                    catch { }
                });
            }
        }

        private void Save()
        {
            var json = JsonSerializer.Serialize(_dict, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_filePath, json);
        }

        public IEnumerator<KeyTextBinding> GetEnumerator()
        {
            foreach (var kv in _dict)
            {
                yield return new KeyTextBinding
                {
                    KeyCode = kv.Key,
                    Text = kv.Value.Main,
                    AltText = kv.Value.Alt
                };
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public TextPair this[int key]
        {
            get
            {
                if (_dict.TryGetValue(key, out TextPair value))
                    return value;
                else return null;
            }
            set
            {
                _dict[key] = value;
            }
        }

    }
}
