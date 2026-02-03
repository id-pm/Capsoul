using Capsoul.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Capsoul.Services
{
    internal class BindDictionaryService : IAppService, IEnumerable<KeyTextBinding>
    {

        #region Singleton
        private static readonly Lazy<BindDictionaryService> _instance = new(() => new BindDictionaryService());

        public static BindDictionaryService Instance => _instance.Value;
        #endregion

        #region IAppService
        
        private bool _isRunning;
        public bool IsRunning => _isRunning;
        public async Task StartAsync(CancellationToken token = default)
        {
            if (_isRunning) return;

            string filePath = AppState.Instance.LastBindDictionary;

            if (!File.Exists(filePath))
                return;
            try
            {
                var json = File.ReadAllText(filePath);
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

            _isRunning = true;
        }
        public async Task StopAsync(CancellationToken token = default)
        {
            if (!_isRunning) return;


            _isRunning = false;
        }
        #endregion

        private List<string> _dictionaries = [];
        
        private Dictionary<int, TextPair> _dict = [];

        private readonly Lock _lock = new();
        private CancellationTokenSource _saveCts;
        
        public int SaveDelayMs { get; set; } = 300;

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
                _dict[key] = pair with { Alt = pair.Main, Main = pair.Alt };
                ScheduleSave();
                return _dict[key];
            }
            return null;
        }

        public void Update(int key, string main = null, string alt = null)
        {
            if (!_dict.TryGetValue(key, out var pair))
                return;

            _dict[key] = pair with
            {
                Main = main ?? pair.Main,
                Alt = alt ?? pair.Alt
            };

            ScheduleSave();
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
        public void ScheduleSave()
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
        private JsonSerializerOptions jso = new()
        {
            WriteIndented = true
        };
        private void Save()
        {
            var json = JsonSerializer.Serialize(_dict, jso);
            File.WriteAllText(AppState.Instance.LastBindDictionary, json);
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
